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
            private int nextId;

            private readonly Dictionary<string, string> ids;

            public ShortIdMap()
            {
                nextId = 1;
                ids = [];
            }

            public string GetShortId(string id)
            {
                if (ids.TryGetValue(id, out string? value))
                {
                    return value;
                }
                value = nextId.ToString(CultureInfo.CurrentCulture);
                ids.Add(id, value);
                nextId++;
                return value;
            }
        }

        private class ReportMaterialInfo
        {
            public required string MachineName { get; set; }

            public double MaterialDensity { get; set; }

            public double MaterialThickness { get; set; }

            public required string MaterialTypeName { get; set; }

            public required string MaterialName { get; set; }

            public double CuttingSpeed { get; set; }

            public double PierceSeconds { get; set; }

            public double RapidSpeed { get; set; }

            public double TravelSpeed { get; set; }
        }

        private static readonly ResourceManager resourceManager = CustomResourceManager.PDFResourceManager();

        private static double PierceSeconds(string machineName)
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

        private static double RapidSpeed(string machineName, string materialName)
        {
            double result = 6350.0;
            switch (machineName.Trim().ToUpperInvariant())
            {
                case "FIB210":
                case "FIB3000":
                    {
                        double num = FiberRapidSpeed(materialName);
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

        private static double FiberRapidSpeed(string materialName)
        {
            string value = "MILDSTEEL".ToUpperInvariant();
            string galvanizedName = "GALVANIZED".ToUpperInvariant();
            string stainlessName = "STAINLESS".ToUpperInvariant();
            string aluminumName = "ALUMINUM".ToUpperInvariant();
            string text = materialName.ToUpperInvariant();
            return text.Contains(galvanizedName, StringComparison.Ordinal)
                ? 5000.0
                : text.Contains(stainlessName, StringComparison.Ordinal) ? 7000.0 : text.Contains(aluminumName, StringComparison.Ordinal) ? 7000.0 : text.Contains(value, StringComparison.Ordinal) ? 5500.0 : 0.0;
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

        public static bool CreateSheetReport(string name, string reportPath, CamCanvas camCanvas, IReadOnlyList<string?> savedFiles, PdfExportSettings pdfExportSettings, PdfExportSettings otherPdfExportSettings, bool isExported = false, Func<int, string>? func = null)
        {
            ArgumentNullException.ThrowIfNull(camCanvas);
            ArgumentNullException.ThrowIfNull(savedFiles);
            ArgumentNullException.ThrowIfNull(pdfExportSettings);
            ArgumentNullException.ThrowIfNull(otherPdfExportSettings);
            if (camCanvas.SelectedPanel is not { } selectedPanel)
            {
                return false;
            }
            bool result = false;
            try
            {
                Configuration configuration = Configuration.GetConfiguration();
                List<NestingReportSheet> nestingReportSheets = [];
                List<NestingReportHeader> headers = [];
                ShortIdMap shortIds = new();
                List<CAMShapeTool> camShapes = [];
                _ = SheetHelper.SaveSheet(camCanvas, selectedPanel.Name);
                SheetHelper.ExecuteOnSheetsInSquence(camCanvas, (wPFCamCanvas, sheet, index, flag) =>
                {
                    if (CanReportSheet(sheet.ReplicationCount, sheet.ToolPath.Count))
                    {
                        if (flag)
                        {
                            SheetHelper.LoadCanvasFromSheetInfo(sheet, wPFCamCanvas);
                        }
                        string machineName;
                        DataRow? material;
                        DataRow? thickness;
                        int materialTypeId;
                        double totalPartsWeight = 0.0;
                        double cuttingLength = 0.0;
                        if (sheet.StockSheetId < 0)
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
                            StockSheetInfo? stockSheetInfo = StockManager.Current.StockSheetInfos.FirstOrDefault(stockSheet => stockSheet.StockSheetInfoId == sheet.StockSheetId);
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
                        double rapidSpeed = RapidSpeed(machineName, materialName);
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
                            LogoPath = pdfExportSettings.CustomerLogo,
                            Repeats = wPFCamCanvas.CurrentSheetReplicateCount
                        };
                        headers.Add(item);
                        double travelSpeed = 15000.0;
                        if (configuration.MeasurementUnit == CommonEnums.EMeasurementUnit.INCH)
                        {
                            rapidSpeed *= 0.03937;
                            travelSpeed *= 0.03937;
                        }
                        ReportMaterialInfo reportMaterialInfo = new()
                        {
                            MachineName = machineName,
                            MaterialDensity = material["MaterialDensity"].ConvertToDoubleSafe(),
                            MaterialThickness = materialThickness,
                            MaterialName = materialName,
                            MaterialTypeName = materialTypeName,
                            CuttingSpeed = thickness["CuttingSpeed"].ConvertToDoubleSafe(),
                            PierceSeconds = PierceSeconds(machineName),
                            RapidSpeed = rapidSpeed,
                            TravelSpeed = travelSpeed
                        };
                        string essiFileName = index < savedFiles.Count ? Path.GetFileName(savedFiles[index]) ?? string.Empty : string.Empty;
                        AddSheetReport(wPFCamCanvas, configuration, reportMaterialInfo, nestingReportSheets, ref totalPartsWeight, ref cuttingLength, camCanvas.GetCurrentCamShapes(), shortIds, isExported ? otherPdfExportSettings : pdfExportSettings, sheet, essiFileName);
                        camShapes.AddRange(camCanvas.GetCurrentCamShapes());
                    }
                }, (wPFCamCanvas, sheet, sheetIndex) =>
                {
                    if (sheet.ReplicationCount != 0)
                    {
                        SheetHelper.LoadCanvasFromSheetInfo(sheet, wPFCamCanvas);
                        CamCanvas.SetFitToScreen();
                        wPFCamCanvas.DoInvalidate();
                        if (Avalonia.Threading.Dispatcher.UIThread.CheckAccess())
                        {
                            Avalonia.Threading.Dispatcher.UIThread.RunJobs(Avalonia.Threading.DispatcherPriority.Render);
                        }
                    }
                });
                List<PartInfo>? list = CollectBevelParts(camCanvas, camShapes);
                if (list is { Count: > 0 } && nestingReportSheets.LastOrDefault() is NestingReportSheet nestingReportSheet)
                {
                    nestingReportSheet.BevelSummary = list;
                }
                if (isExported)
                {
                    ExcelReportHelper excelReportHelper = new();
                    string path = reportPath;
                    bool multipleSheets = camCanvas.MultiSheetFileNames.Count > 1;
                    result = otherPdfExportSettings.SavePdfSeparately ? excelReportHelper.CreateSheetPlanSheetBySheet(path, new NestingReport
                    {
                        Headers = headers,
                        Content = nestingReportSheets
                    }, otherPdfExportSettings, multipleSheets, pdfExportSettings) : excelReportHelper.CreateSheetPlan(path, new NestingReport
                    {
                        Headers = headers,
                        Content = nestingReportSheets
                    }, otherPdfExportSettings);
                }
                else if (configuration.PdfExportSettings.SavePdfSeparately)
                {
                    bool isMultiSheet = camCanvas.MultiSheetFileNames.Count > 1;
                    result = PdfHelper.SavePdfSheetBySheet(reportPath, new NestingReport
                    {
                        Headers = headers,
                        Content = nestingReportSheets
                    }, pdfExportSettings, isMultiSheet, func);
                }
                else
                {
                    result = PdfHelper.CreateSheetPlan(reportPath, new NestingReport
                    {
                        Headers = headers,
                        Content = nestingReportSheets
                    }, pdfExportSettings);
                }
            }
            catch (IOException)
            {
                throw;
            }
            catch (Exception exception) when (ErrorPolicy.IsRecoverable(exception))
            {
                ExceptionHelper.LogError("Pdf report generation fail", exception);
                _ = SheetHelper.LoadSheetToCanvas(name, camCanvas);
            }
            return result;
        }

        public static string AppendWeightV2(string value, CommonEnums.EMeasurementUnit measurementUnit)
        {
            return measurementUnit == CommonEnums.EMeasurementUnit.INCH ? AppendInParentheses(value, "Lb") : AppendInParentheses(value, "Kg");
        }

        public static string AppendTime(TimeSpan timeSpan)
        {
            double num = timeSpan.Seconds + (timeSpan.Milliseconds / 1000.0);
            return $"{CalculateHoursFrom(timeSpan):d2}:{timeSpan.Minutes:d2}:{Convert.ToInt32(num.Round()):d2}";
        }

        public static string AppendTime(TimeSpan timeSpan, bool isTotal)
        {
            return isTotal ? AppendTime(timeSpan) : $"{CalculateHoursFrom(timeSpan):d2}:{timeSpan.Minutes:d2}:{timeSpan.Seconds:d2}";
        }

        public static string CalculateHoursFrom(TimeSpan timeSpan)
        {
            return timeSpan.Days > 0
                ? (timeSpan.Hours + TimeSpan.FromDays(timeSpan.Days).TotalHours).ToString(CultureInfo.CurrentCulture)
                : timeSpan.Hours.ToString(CultureInfo.CurrentCulture);
        }

        public static string AppendUnit(string value)
        {
            return AppendWithSpace(value, GetReportUnit());
        }

        public static string AppendUnitV2(string value)
        {
            return AppendInParentheses(value, GetReportUnit());
        }

        private static string GetReportUnit()
        {
            return Configuration.GetConfiguration().MeasurementUnit == CommonEnums.EMeasurementUnit.INCH ? "inch" : "mm";
        }

        public static TimeSpan GetDisplayTime(TimeSpan timeSpan)
        {
            double num = timeSpan.Seconds + (timeSpan.Milliseconds / 1000.0);
            int seconds = Convert.ToInt32(num.Round());
            return new TimeSpan(timeSpan.Days, timeSpan.Hours, timeSpan.Minutes, seconds);
        }

        private static List<PartInfo>? CollectBevelParts(CamCanvas camCanvas, List<CAMShapeTool> camShapes)
        {
            if (ApplicationInfo.IsPipeCAM())
            {
                return null;
            }
            ShortIdMap shortIdMap = new();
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
                        StrCirlceDiameters = DescribeCircleDiameters(cAMShapeTool),
                        Name = item.Key.Title,
                        Width = boundingRectWOThreshold.Width.Round(2),
                        Height = boundingRectWOThreshold.Height.Round(2)
                    };
                    FindMatchingPartShapes(item.Key, camShapes, out List<CAMShapeTool> otherCamShapes);
                    List<PartInfo> bevelParts = CreateBevelPartInfos(item.Key, partInfo, otherCamShapes, camCanvas, shortIdMap);
                    if (!bevelParts.IsNullOrEmpty())
                    {
                        partInfo.BevelParts = bevelParts;
                    }
                    list.Add(partInfo);
                }
                return list;
            }
            catch (Exception exception) when (ErrorPolicy.IsRecoverable(exception))
            {
                ExceptionHelper.LogError(exception);
            }
            return null;
        }

        private static void AddSheetReport(CamCanvas camCanvas, Configuration configuration, ReportMaterialInfo material, List<NestingReportSheet> nestingReportSheets, ref double totalPartsWeight, ref double cuttingLength, List<CAMShapeTool> camShapes, ShortIdMap shortIds, PdfExportSettings pdfExportSettings, SheetInfo sheetInfo, string essiFileName)
        {
            double materialDensity = material.MaterialDensity;
            double materialThickness = material.MaterialThickness;
            double cuttingSpeed = material.CuttingSpeed;
            double num = material.PierceSeconds;
            double rapidSpeed = material.RapidSpeed;
            List<PartInfo> list = [];
            double sheetWeight = SheetHelper.CalculateWeight(camCanvas.Width, camCanvas.Height, materialThickness, materialDensity, configuration.MeasurementUnit);
            List<UsedPortionTool> usedPortions = camCanvas.StockSheetId >= 0 && StockHelper.FindStockSheetInfo(camCanvas.StockSheetId) is StockUsedSheetInfo usedSheet
                ? StockHelper.CreateUsedPortionTools(usedSheet)
                : [.. camCanvas.DataModel.InformerLayer.Objects.OfType<UsedPortionTool>()];
            if (!usedPortions.IsNullOrEmpty())
            {
                List<CloseShapeTool> source = MergeOverlappingPortions([.. usedPortions]);
                double area = source.Sum(closeShape => closeShape.GetNetArea());
                double weight = SheetHelper.CalculateWeight(area, materialThickness, materialDensity, configuration.MeasurementUnit);
                sheetWeight -= weight;
            }
            pdfExportSettings ??= PdfExportSettings.GetDefaultPdfExportSettings();
            Dictionary<SinglePartInfo, int> singlePartInfosFromCamShapes = PartPanelHelper.GetSinglePartInfosFromCamShapes(camShapes, camCanvas);
            List<CAMShapeTool> otherCamShapes = [.. camShapes.Where(camShapeTool => camShapeTool.CAMShapeParam.CommonCutObjects.Count > 0)];
            Dictionary<string, string> lookup = MapShapesToPartIds(camCanvas, otherCamShapes);
            List<Utils.PerimeterDetail> perimeterDetails = [];
            List<IPartInfo> partInfos = [];
            TimeSpan timeSpan = TimeSpan.FromSeconds(0.0);
            TimeSpan totalPartCuttingTime = default;
            List<LeadPoint> leadPoints = [.. camCanvas.ToolPath.Skip(1)];
            foreach (KeyValuePair<SinglePartInfo, int> pair in singlePartInfosFromCamShapes)
            {
                if (pair.Key.RealPart is not CAMShapeTool realPart || pair.Key.Part is not CAMShapeTool part)
                {
                    continue;
                }
                List<CAMShapeTool>? thirdCamShapes = CommonCutShapesOf(part, lookup, otherCamShapes);
                KeyValuePair<SinglePartInfo, int> keyValuePair = pair;
                PartInfo partInfo = new();
                RectangleF boundingRectWOThreshold = realPart.GetBoundingRectWOThreshold();
                KeyValuePair<SinglePartInfo, int> thirdKeyValuePair = pair;
                partInfo.Name = thirdKeyValuePair.Key.Title;
                int quantity = Utils.CalculateQuantity(camCanvas, part, thirdCamShapes);
                if (pdfExportSettings.ShowOnlyLeadGeneratedParts == false || quantity != 0)
                {
                    KeyValuePair<SinglePartInfo, int> fourthKeyValuePair = pair;
                    partInfos.Add(fourthKeyValuePair.Key);
                    Utils.PerimeterDetail perimeterDetail = Utils.CalculatePerimeterRealParts(camCanvas, part, thirdCamShapes);
                    perimeterDetails.Add(perimeterDetail);
                    partInfo.Quantity = quantity;
                    partInfo.Width = boundingRectWOThreshold.Width.Round(2);
                    partInfo.Height = boundingRectWOThreshold.Height.Round(2);
                    partInfo.NetWeight = SheetHelper.CalculateWeight(realPart.GetNetArea(), materialThickness, materialDensity, configuration.MeasurementUnit);
                    Utils.PerimeterDetail otherPerimeterDetail = new();
                    KeyValuePair<SinglePartInfo, int> fifthKeyValuePair = pair;
                    partInfo.CuttingTime = PartCuttingTime(camCanvas, fifthKeyValuePair.Key, configuration, camCanvas.ToolPath, material, out otherPerimeterDetail);
                    partInfo.Perimeter = Math.Round(otherPerimeterDetail.CuttingPerimeter, 4);
                    totalPartsWeight += Math.Round(partInfo.NetWeight, 3) * partInfo.Quantity;
                    cuttingLength += perimeterDetail.CuttingPerimeter + perimeterDetail.OpenPerimeter;
                    partInfo.StrCirlceDiameters = DescribeCircleDiameters(realPart);
                    keyValuePair = pair;
                    if (keyValuePair.Key.ExtraInfo != null)
                    {
                        keyValuePair = pair;
                        partInfo.Note = keyValuePair.Key.ExtraInfo.Note;
                        keyValuePair = pair;
                        partInfo.Note1 = keyValuePair.Key.ExtraInfo.Note1;
                    }
                    list.Add(partInfo);
                }
            }
            timeSpan = timeSpan.Add(CommonCutCuttingTime(cuttingSpeed, camCanvas, [.. leadPoints], [.. camShapes]));
            ExtraPerimeter extraPerimeter = CalculateExtraPerimeter(leadPoints, camShapes);
            cuttingLength += extraPerimeter.CuttingLengthAdjustment;
            ExtraTime extraTime = ToCuttingTime(cuttingSpeed, extraPerimeter);
            TimeSpan markingTime = TimeSpan.FromMinutes(extraPerimeter.MarkingPerimeter / rapidSpeed);
            int pierceCount = 0;
            TimeSpan ts = ToolPathCuttingTime(camCanvas.ToolPath, cuttingSpeed, out int markedCount);
            pierceCount = 0 + markedCount;
            double piercingSeconds = num;
            TimeSpan piercingTime = TimeSpan.FromSeconds(piercingSeconds * pierceCount);
            TimeSpan leadInLeadOutTime = TimeSpan.Zero;
            if (markedCount > 0)
            {
                leadInLeadOutTime = leadInLeadOutTime.Add(ts);
            }
            TimeSpan rapidTraversingTime = RapidTravelTime(configuration.MeasurementUnit, pierceCount, camCanvas);
            timeSpan = timeSpan.Add(RemnantCuttingTime(cuttingSpeed, camCanvas));
            bool flag = false;
            double usedWeight = sheetWeight;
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
            usedWeight -= RemnantWeight(configuration.MeasurementUnit, materialThickness, materialDensity, usedPortions, camCanvas);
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
                SaveSheetImage(camCanvas, text, pdfExportSettings);
            }
            finally
            {
                if (flag)
                {
                    camCanvas.RemnantShapes = originalRemnants;
                }
            }
            List<string> shapesImgFilePaths = SavePartImages(partInfos, pdfExportSettings.IsFillColorAllowed, shortIds);
            double totalWasteWeight = usedWeight - totalPartsWeight;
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
                PiercingNo = CountPiercings(camCanvas.ToolPath),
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
            NestingReportSheet otherNestingReportSheet = nestingReportSheet;
            if (pdfExportSettings.ShowCuttingCost)
            {
                otherNestingReportSheet.CurrencyCulture = ConsumableCostHelper.GetCurrencyCulture();
                otherNestingReportSheet.CuttingCost = ConsumableCostHelper.GetCuttingCost(otherNestingReportSheet, camCanvas);
                otherNestingReportSheet.MetalCost = ConsumableCostHelper.GetMetalCost(otherNestingReportSheet);
                otherNestingReportSheet.ScrapMetalCost = ConsumableCostHelper.GetScrapMetalCost(totalWasteWeight);
                otherNestingReportSheet.TotalCuttingCost = otherNestingReportSheet.CuttingCost + otherNestingReportSheet.MetalCost + otherNestingReportSheet.ScrapMetalCost;
            }
            nestingReportSheets.Add(otherNestingReportSheet);
        }

        private static List<PartInfo> CreateBevelPartInfos(SinglePartInfo singlePartInfo, PartInfo template, List<CAMShapeTool> camShapes, CamCanvas camCanvas, ShortIdMap shortIds)
        {
            List<PartInfo> list = [];
            try
            {
                if (CollectPartBevels(singlePartInfo, camShapes, out Dictionary<string, Dictionary<string, List<IBevel>>> lookup) && !lookup.IsNullOrEmpty())
                {
                    foreach (KeyValuePair<string, Dictionary<string, List<IBevel>>> item in lookup)
                    {
                        string key = item.Key;
                        Dictionary<string, List<IBevel>> dictionary = lookup[key];
                        if (dictionary.IsNullOrEmpty())
                        {
                            continue;
                        }
                        foreach (KeyValuePair<string, List<IBevel>> familyEntry in dictionary)
                        {
                            PartInfo partInfo = (PartInfo)template.Clone();
                            List<IBevel> value = familyEntry.Value;
                            List<IPartInfo> partInfos = [singlePartInfo];
                            List<IPartInfo> parts = partInfos;
                            List<string> imagePaths = SavePartImages(parts, camCanvas.ConfigurationSettings.IsFillPartsWithColor, shortIds, "Bevel_");
                            string? imagePath = imagePaths.FirstOrDefault();
                            if (!string.IsNullOrEmpty(imagePath))
                            {
                                partInfo.ShapesImgFilePath = imagePath;
                            }
                            foreach (IBevel bevel in value)
                            {
                                partInfo.Note = !string.IsNullOrEmpty(partInfo.Note) ? $"{partInfo.Note} {Environment.NewLine} {DescribeBevel(bevel)}" : $"{DescribeBevel(bevel)}";
                            }
                            list.Add(partInfo);
                        }
                    }
                }
            }
            catch (Exception exception) when (ErrorPolicy.IsRecoverable(exception))
            {
                ExceptionHelper.LogError(exception);
            }
            return list;
        }

        private static string DescribeBevel(IBevel bevel)
        {
            StringBuilder stringBuilder = new();
            if (bevel.TopAngle != 0.0)
            {
                _ = stringBuilder.Append(string.Format(CultureInfo.CurrentCulture, " {0} : {1} ", Localized("Top_Bevel_Angle"), bevel.TopAngle.ToString(CultureInfo.CurrentCulture)));
                _ = stringBuilder.Append(string.Format(CultureInfo.CurrentCulture, " {0} : {1} ", Localized("Top_Bevel_Height"), bevel.TopHeight.ToString(CultureInfo.CurrentCulture)));
            }
            if (bevel.SideHeight != 0.0)
            {
                _ = stringBuilder.Append(string.Format(CultureInfo.CurrentCulture, " {0} : {1} ", Localized("Side_Height"), bevel.SideHeight.ToString(CultureInfo.CurrentCulture)));
            }
            if (bevel.BottomAngle != 0.0)
            {
                _ = stringBuilder.Append(string.Format(CultureInfo.CurrentCulture, " {0} : {1} ", Localized("Bottom_Bevel_Angle"), bevel.BottomAngle.ToString(CultureInfo.CurrentCulture)));
                _ = stringBuilder.Append(string.Format(CultureInfo.CurrentCulture, " {0} : {1} ", Localized("Bottom_Bevel_Height"), bevel.BottomHeight.ToString(CultureInfo.CurrentCulture)));
            }
            return stringBuilder.ToString();
        }

        private static void FindMatchingPartShapes(SinglePartInfo singlePartInfo, List<CAMShapeTool> firstCamShapes, out List<CAMShapeTool> secondCamShapes)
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
            catch (Exception exception) when (ErrorPolicy.IsRecoverable(exception))
            {
                ExceptionHelper.LogError(exception);
            }
        }

        public static bool CompareShapesForBevel(CAMShapeTool? camShapeTool, CAMShapeTool otherCamShapeTool)
        {
            try
            {
                ArgumentNullException.ThrowIfNull(camShapeTool);
                List<IDrawObject> drawingObjects = camShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects;
                ArgumentNullException.ThrowIfNull(otherCamShapeTool);
                List<IDrawObject> otherDrawingObjects = otherCamShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects;
                bool result = HaveSameEdgeBevels(drawingObjects, otherDrawingObjects);
                List<CloseShapeTool> closedShapeInnerObjects = camShapeTool.CAMShapeParam.ClosedShapeInnerObjects;
                List<CloseShapeTool> otherClosedShapeInnerObjects = otherCamShapeTool.CAMShapeParam.ClosedShapeInnerObjects;
                return (closedShapeInnerObjects.IsNullOrEmpty() || otherClosedShapeInnerObjects.IsNullOrEmpty() || HaveSameContourBevels(closedShapeInnerObjects, otherClosedShapeInnerObjects)) && result;
            }
            catch (Exception exception) when (ErrorPolicy.IsRecoverable(exception))
            {
                ExceptionHelper.LogError(exception);
            }
            return false;
        }

        private static bool HaveSameContourBevels(List<CloseShapeTool> firstCloseShapes, List<CloseShapeTool> secondCloseShapes)
        {
            if (!firstCloseShapes.IsNullOrEmpty() && !firstCloseShapes.IsNullOrEmpty())
            {
                try
                {
                    for (int i = 0; i < firstCloseShapes.Count; i++)
                    {
                        CloseShapeTool contour = firstCloseShapes[i];
                        CloseShapeTool closeShape = secondCloseShapes[i];
                        if (!CompareShapesForBevel(contour, closeShape))
                        {
                            return false;
                        }
                    }
                }
                catch (Exception exception) when (ErrorPolicy.IsRecoverable(exception))
                {
                    ExceptionHelper.LogError(exception);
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
            List<IDrawObject> otherDrawingObjects = secondCloseShape.CloseShapeParam.DrawingObjects;
            return HaveSameEdgeBevels(drawingObjects, otherDrawingObjects);
        }

        private static bool HaveSameEdgeBevels(List<IDrawObject> firstDrawObjects, List<IDrawObject> secondDrawObjects)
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
            catch (Exception exception) when (ErrorPolicy.IsRecoverable(exception))
            {
                ExceptionHelper.LogError(exception);
            }
            return true;
        }

        private static bool CollectPartBevels(SinglePartInfo singlePartInfo, List<CAMShapeTool> camShapes, out Dictionary<string, Dictionary<string, List<IBevel>>> bevelsByPart)
        {
            bevelsByPart = [];
            try
            {
                if (camShapes.IsNullOrEmpty() || singlePartInfo == null)
                {
                    return false;
                }
                Dictionary<string, Dictionary<string, List<IBevel>>> collected = [];
                List<CAMShapeTool> list = [.. camShapes.Where(camShape => string.Equals(camShape.Data?.ToString(), singlePartInfo.Data, StringComparison.Ordinal))];
                foreach (CAMShapeTool item in list)
                {
                    if (!BevelShapeHelper.HasAnyBevelCloseShape(item))
                    {
                        continue;
                    }
                    if (!collected.TryGetValue(item.FamilyId, out Dictionary<string, List<IBevel>>? value))
                    {
                        collected.Add(item.FamilyId, new Dictionary<string, List<IBevel>>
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
                            AddPartBevels(item.FamilyId, item.UniqueID, [bevel], ref collected);
                        }
                    }
                    Dictionary<string, List<IBevel>> bevelGroups = GroupBevelsByFamily([.. item.CAMShapeParam.ClosedShapeInnerObjects.Distinct(new CloseShapeEqualityComparer())]);
                    if (bevelGroups.IsNullOrEmpty())
                    {
                        continue;
                    }
                    foreach (KeyValuePair<string, List<IBevel>> bevelGroup in bevelGroups)
                    {
                        AddPartBevels(item.FamilyId, item.UniqueID, bevelGroup.Value, ref collected);
                    }
                }
                bevelsByPart = collected;
            }
            catch (Exception exception) when (ErrorPolicy.IsRecoverable(exception))
            {
                ExceptionHelper.LogError(exception);
            }
            return true;
        }

        private static Dictionary<string, List<IBevel>> GroupBevelsByFamily(List<CloseShapeTool> closeShapes)
        {
            Dictionary<string, List<IBevel>> lookup = [];
            foreach (CloseShapeTool item in closeShapes)
            {
                if (!lookup.ContainsKey(item.FamilyId))
                {
                    lookup.Add(item.FamilyId, []);
                }
                _ = AddContourBevels(item, ref lookup);
            }
            return lookup;
        }

        private static Dictionary<string, List<IBevel>> AddContourBevels(CloseShapeTool closeShape, ref Dictionary<string, List<IBevel>> bevelsByFamily)
        {
            if (BevelShapeHelper.HasBevelParameters(closeShape))
            {
                (IEnumerable<IBevel> bottomOnly, IEnumerable<IBevel> topOnly, IEnumerable<IBevel> doubleSided) =
                    GroupContourBevels(closeShape);
                string familyId = closeShape.FamilyId;
                List<IBevel> existing = bevelsByFamily[familyId];
                if (existing.IsNullOrEmpty())
                {
                    foreach (IBevel bevel in bottomOnly.Concat(topOnly).Concat(doubleSided))
                    {
                        AddFamilyBevels(familyId, [bevel], ref bevelsByFamily);
                    }
                }
                else
                {
                    existing.AddRange(bottomOnly);
                    existing.AddRange(topOnly);
                    foreach (IBevel bevel in doubleSided)
                    {
                        AddFamilyBevels(familyId, [bevel], ref bevelsByFamily);
                    }
                }
            }
            return bevelsByFamily;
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

        private static void AddPartBevels(string familyId, string uniqueID, List<IBevel> bevels, ref Dictionary<string, Dictionary<string, List<IBevel>>> bevelsByFamily)
        {
            BevelEqualityComparer comparer = new();
            Dictionary<string, List<IBevel>> dictionary = bevelsByFamily[familyId];
            if (dictionary.IsNullOrEmpty())
            {
                Dictionary<string, List<IBevel>> partBevelGroups = new()
                {
                    { uniqueID, [] }
                };
                Dictionary<string, List<IBevel>> value = partBevelGroups;
                bevelsByFamily[familyId] = value;
            }
            else
            {
                List<IBevel> list = dictionary[uniqueID];
                list.AddRange(bevels);
                List<IBevel> otherBevels = [.. list.Distinct(comparer)];
                dictionary[uniqueID] = otherBevels;
            }
        }

        private static void AddFamilyBevels(string familyId, List<IBevel> bevels, ref Dictionary<string, List<IBevel>> bevelsByFamily)
        {
            BevelEqualityComparer comparer = new();
            List<IBevel> otherBevels = bevelsByFamily[familyId];
            if (otherBevels.IsNullOrEmpty())
            {
                bevelsByFamily[familyId] = bevels;
                return;
            }
            List<IBevel> list = bevelsByFamily[familyId];
            list.AddRange(bevels);
            List<IBevel> value = [.. list.Distinct(comparer)];
            bevelsByFamily[familyId] = value;
        }

        private static List<CloseShapeTool> MergeOverlappingPortions(List<UsedPortionTool> usedPortions)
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

        private static Dictionary<string, string> MapShapesToPartIds(CamCanvas camCanvas, List<CAMShapeTool> camShapes)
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

        private static List<CAMShapeTool>? CommonCutShapesOf(CAMShapeTool part, Dictionary<string, string> partIds,
            List<CAMShapeTool> commonCutShapes)
        {
            return partIds.ContainsValue(part.Id)
                ? [.. commonCutShapes.Where(shape => partIds.Any(pair => pair.Key == shape.UniqueID && pair.Value == part.Id))]
                : null;
        }

        /// <summary>The figures of the open sheet that the CAM panel shows. Piercings need a current toolpath.</summary>
        internal static SheetFigures SummarizeSheet(CamCanvas camCanvas)
        {
            List<CAMShapeTool> camShapes = [.. camCanvas.DataModel.ActiveDrawingObjects.OfType<CAMShapeTool>()];
            double sheetArea = (double)camCanvas.Width * camCanvas.Height;
            double utilization = sheetArea > 0 ? camShapes.Sum(shape => shape.GetNetArea()) / sheetArea : 0;
            bool hasToolPath = camCanvas.ToolPath.Count > 1 && camCanvas.IsToolPathCurrent;
            List<CAMShapeTool> commonCutShapes = [.. camShapes.Where(shape => shape.CAMShapeParam.CommonCutObjects.Count > 0)];
            Dictionary<string, string> partIds = MapShapesToPartIds(camCanvas, commonCutShapes);
            double length = 0;
            foreach (SinglePartInfo info in PartPanelHelper.GetSinglePartInfosFromCamShapes(camShapes, camCanvas).Keys)
            {
                if (info.Part is CAMShapeTool part)
                {
                    Utils.PerimeterDetail detail = Utils.CalculatePerimeterRealParts(camCanvas, part, CommonCutShapesOf(part, partIds, commonCutShapes));
                    length += detail.CuttingPerimeter + detail.OpenPerimeter;
                }
            }
            length += CalculateExtraPerimeter([.. camCanvas.ToolPath.Skip(1)], camShapes).CuttingLengthAdjustment;
            return new SheetFigures(utilization, hasToolPath ? CountPiercings(camCanvas.ToolPath) : null, length);
        }

        private static ExtraPerimeter CalculateExtraPerimeter(List<LeadPoint> leadPoints, List<CAMShapeTool> camShapes)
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

        private static TimeSpan CommonCutCuttingTime(double cuttingSpeed, CamCanvas camCanvas, List<LeadPoint> leadPoints, List<CAMShapeTool> camShapes)
        {
            TimeSpan result = TimeSpan.Zero;
            List<AutoOrderedCommonCutCloseShapeLeadPoint> list = [.. leadPoints.Where(candidate => candidate is AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint && autoOrderedCommonCutCloseShapeLeadPoint.IsSliceCut).Cast<AutoOrderedCommonCutCloseShapeLeadPoint>()];
            List<LeadPoint> otherLeadPoints = [.. leadPoints.Except(list)];
            for (int num = 0; num < list.Count; num++)
            {
                AutoOrderedCommonCutCloseShapeLeadPoint otherAutoOrderedCommonCutCloseShapeLeadPoint = list[num];
                List<CAMShapeTool> otherCamShapes = [.. camShapes.Where(camShape => otherAutoOrderedCommonCutCloseShapeLeadPoint.ParticipatedCamShapesUniqueIds.Contains(camShape.UniqueID))];
                if (otherCamShapes.IsNullOrEmpty())
                {
                    continue;
                }
                for (int index = 0; index < otherCamShapes.Count; index++)
                {
                    CAMShapeTool cAMShapeTool = otherCamShapes[index];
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
                            timeSpan = OutlineCuttingTime(cuttingSpeed, singlePartInfo);
                        }
                        else if (partInfoFromData is ConnectedPartInfo connectedPartInfo)
                        {
                            timeSpan = ConnectedOutlineCuttingTime(cuttingSpeed, connectedPartInfo);
                        }
                        if (!(timeSpan == TimeSpan.Zero))
                        {
                            result = result.Add(TimeSpan.FromSeconds(timeSpan.TotalSeconds.Round()));
                        }
                    }
                }
            }
            for (int shapeIndex = 0; shapeIndex < camShapes.Count; shapeIndex++)
            {
                CAMShapeTool camShapeTool = camShapes[shapeIndex];
                if (camShapeTool == null)
                {
                    continue;
                }
                List<LeadPoint> thirdLeadPoints = LeadPointsOfShape(camShapeTool, otherLeadPoints);
                if (thirdLeadPoints.IsNullOrEmpty())
                {
                    continue;
                }
                string? data = camShapeTool.Data?.ToString();
                if (string.IsNullOrEmpty(data))
                {
                    continue;
                }
                IPartInfo? otherPartInfoFromData = PartPanelHelper.GetPartInfoFromData(data, camCanvas);
                if (otherPartInfoFromData == null)
                {
                    continue;
                }
                TimeSpan otherTimeSpan = TimeSpan.Zero;
                if (otherPartInfoFromData is SinglePartInfo otherSinglePartInfo)
                {
                    otherTimeSpan = SinglePartCuttingTime(cuttingSpeed, otherSinglePartInfo, thirdLeadPoints);
                }
                else if (otherPartInfoFromData is ConnectedPartInfo otherConnectedPartInfo)
                {
                    otherTimeSpan = ConnectedPartCuttingTime(cuttingSpeed, otherConnectedPartInfo, thirdLeadPoints);
                }
                if (!(otherTimeSpan == TimeSpan.Zero))
                {
                    result = result.Add(TimeSpan.FromSeconds(otherTimeSpan.TotalSeconds.Round()));
                    thirdLeadPoints.ForEach(candidate =>
                    {
                        _ = otherLeadPoints.Remove(candidate);
                    });
                }
            }
            return result;
        }

        private static TimeSpan OutlineCuttingTime(double cuttingSpeed, SinglePartInfo singlePartInfo)
        {
            return singlePartInfo.RealPart is CAMShapeTool camShape
                ? ContourCuttingTime(CommonEnums.EOperationMode.Cutting, cuttingSpeed, camShape.CAMShapeParam.ClosedShapeOuterLayer)
                : TimeSpan.Zero;
        }

        private static TimeSpan SinglePartCuttingTime(double cuttingSpeed, SinglePartInfo singlePartInfo, List<LeadPoint> leadPoints)
        {
            TimeSpan result = TimeSpan.Zero;
            if (singlePartInfo.RealPart is not CAMShapeTool camShape)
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
                        TimeSpan timeSpan = LeadCuttingTime(CommonEnums.EOperationMode.OpenShape, cuttingSpeed, leadPoint, camShape);
                        if (timeSpan != TimeSpan.Zero)
                        {
                            result = result.Add(timeSpan);
                        }
                    }
                }
                else
                {
                    TimeSpan otherTimeSpan = LeadCuttingTime(CommonEnums.EOperationMode.Cutting, cuttingSpeed, leadPoint, camShape);
                    if (otherTimeSpan != TimeSpan.Zero)
                    {
                        result = result.Add(otherTimeSpan);
                    }
                }
            }
            return result;
        }

        private static TimeSpan ConnectedOutlineCuttingTime(double cuttingSpeed, ConnectedPartInfo connectedPartInfo)
        {
            TimeSpan result = TimeSpan.Zero;
            foreach (KeyValuePair<IPartInfo, int> parentPart in connectedPartInfo.RequireParentParts())
            {
                if (parentPart.Key is SinglePartInfo singlePart)
                {
                    TimeSpan timeSpan = OutlineCuttingTime(cuttingSpeed, singlePart);
                    if (timeSpan != TimeSpan.Zero)
                    {
                        result += TimeSpan.FromSeconds(timeSpan.TotalSeconds * parentPart.Value);
                    }
                }
            }
            return result;
        }

        private static TimeSpan ConnectedPartCuttingTime(double cuttingSpeed, ConnectedPartInfo connectedPartInfo, List<LeadPoint> leadPoints)
        {
            TimeSpan result = TimeSpan.Zero;
            List<CAMShapeTool> camShapes = [.. connectedPartInfo.RequireParentParts().Keys.OfType<SinglePartInfo>().Select(part => part.RealPart).OfType<CAMShapeTool>()];
            for (int num = 0; num < leadPoints.Count; num++)
            {
                LeadPoint leadPoint = leadPoints[num];
                if (leadPoint is InnerCloseShapeLeadPoint)
                {
                    TimeSpan timeSpan = LeadCuttingTimeInShapes(CommonEnums.EOperationMode.Cutting, cuttingSpeed, leadPoint, camShapes);
                    if (timeSpan != TimeSpan.Zero)
                    {
                        result = result.Add(timeSpan);
                    }
                    continue;
                }
                if (leadPoint is OpenShapeLeadPoint)
                {
                    TimeSpan otherTimeSpan = LeadCuttingTimeInShapes(CommonEnums.EOperationMode.OpenShape, cuttingSpeed, leadPoint, camShapes);
                    if (otherTimeSpan != TimeSpan.Zero)
                    {
                        result = result.Add(otherTimeSpan);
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
                        result += ConnectedOutlineCuttingTime(cuttingSpeed, connectedPartInfo);
                    }
                    else
                    {
                        TimeSpan secondTimeSpan = LeadCuttingTimeInShapes(CommonEnums.EOperationMode.Cutting, cuttingSpeed, leadPoint, camShapes);
                        if (secondTimeSpan != TimeSpan.Zero)
                        {
                            result = result.Add(secondTimeSpan);
                        }
                    }
                    continue;
                }
                result += ConnectedOutlineCuttingTime(cuttingSpeed, connectedPartInfo);
            }
            return result;
        }

        private static TimeSpan LeadCuttingTimeInShapes(CommonEnums.EOperationMode eOperationMode, double cuttingSpeed, LeadPoint leadPoint, List<CAMShapeTool> camShapes)
        {
            int num = 0;
            TimeSpan timeSpan;
            while (true)
            {
                if (num < camShapes.Count)
                {
                    timeSpan = LeadCuttingTime(eOperationMode, cuttingSpeed, leadPoint, camShapes[num]);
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

        private static TimeSpan LeadCuttingTime(CommonEnums.EOperationMode eOperationMode, double cuttingSpeed, LeadPoint leadPoint, CAMShapeTool camShape)
        {
            _ = Configuration.GetConfiguration();
            CloseShapeTool? matchingContour = FindMatchingContour(leadPoint.OriginalDrawObject as CloseShapeTool, camShape);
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
                        matchingContour = CloseShapeTool.CreateCloseShapeFromShapes(bevelLeadPoint.DrawObjects);
                        zero += ContourCuttingTime(eOperationMode, cuttingSpeed, matchingContour);
                    }
                    return zero;
                }
            }
            IShapeParameter? shape = leadPoint.DrawObjects.FirstOrDefault()?.ShapeParam;
            if (shape is not null && shape.HasBevel())
            {
                double otherSheetThicknessBasedOnCurrentCuttingSequence = BevelShapeHelper.GetSheetThicknessBasedOnCurrentCuttingSequence(shape.Bevel, leadPoint.Type, leadPoint.GetCuttingSequence());
                if (generateEssiCommandV.MaterialThicknessDetails == null)
                {
                    generateEssiCommandV.LoadMaterialThicknessDetails();
                }
                double bevelCuttingSpeedForSide = generateEssiCommandV.GetBevelCuttingSpeedForSide(otherSheetThicknessBasedOnCurrentCuttingSequence);
                cuttingSpeed = bevelCuttingSpeedForSide;
            }
            return ContourCuttingTime(eOperationMode, cuttingSpeed, matchingContour);
        }

        private static TimeSpan ContourCuttingTime(CommonEnums.EOperationMode eOperationMode, double cuttingSpeed, CloseShapeTool? closeShape)
        {
            if (closeShape == null)
            {
                return TimeSpan.Zero;
            }
            double num = Utils.CalculatePerimeter(closeShape.CloseShapeParam.DrawingObjects, eOperationMode);
            return TimeSpan.FromMinutes(num / cuttingSpeed);
        }

        private static CloseShapeTool? FindMatchingContour(CloseShapeTool? closeShape, CAMShapeTool camShape)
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

        private static List<LeadPoint> LeadPointsOfShape(CAMShapeTool camShape, List<LeadPoint> leadPoints)
        {
            return [.. leadPoints.Where(leadPoint => leadPoint.CamShape != null && leadPoint.CamShape == camShape)];
        }

        private static ExtraTime ToCuttingTime(double cuttingSpeed, ExtraPerimeter extraPerimeter)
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

        private static TimeSpan RapidTravelTime(CommonEnums.EMeasurementUnit eMeasurementUnit, double pierceCount, CamCanvas camCanvas)
        {
            double num = 15000.0;
            if (eMeasurementUnit == CommonEnums.EMeasurementUnit.INCH)
            {
                num *= 0.03937;
            }
            TimeSpan timeSpan = TimeSpan.FromMinutes(ToolPathTravelDistance(camCanvas.OriginPoint, camCanvas.ToolPath) / num);
            int markingCount = camCanvas.ToolPath.Count(leadPoint => leadPoint.GetType() == typeof(MarkingShapeLeadPoint));
            TimeSpan ts = TimeSpan.FromSeconds((pierceCount + 1.0) * 1.2 * 2.0);
            TimeSpan ts2 = TimeSpan.FromSeconds(markingCount * 1.2 * 2.0);
            return timeSpan.Add(ts).Add(ts2);
        }

        private static TimeSpan RemnantCuttingTime(double cuttingSpeed, CamCanvas camCanvas)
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

        private static double RemnantWeight(CommonEnums.EMeasurementUnit eMeasurementUnit, double materialThickness, double materialDensity, List<UsedPortionTool> usedPortions, CamCanvas camCanvas)
        {
            double num = 0.0;
            if (camCanvas.RemnantShapes == null)
            {
                return num;
            }
            List<RemnantHelper.RemnantCandidate>? list = RemnantHelper.FindRemnantCandidates(camCanvas.CanvasRect, [.. camCanvas.GetCamShapes()], camCanvas.RemnantShapes, usedPortions);
            if (list.IsNullOrEmpty())
            {
                return num;
            }
            for (int i = 0; i < list.Count; i++)
            {
                RemnantHelper.RemnantCandidate @class = list[i];
                if (@class == null || @class.Contour == null)
                {
                    continue;
                }
                using SkiaSharp.SKPath geometry = ShapeClippingHelper.CreatePath(CanvasContour.DescribeCadContours(@class.Contour));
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

        private static int CountPiercings(ToolPath toolPath)
        {
            List<LeadPoint> list = [.. toolPath.Skip(1)];
            List<LeadPoint> leadPoints = [.. list.Where(candidate => candidate is AutoOrderedCommonCutCloseShapeLeadPoint or MicroJointCloseShapeLeadPoint or CutEdgeNotCutEdgeCloseShapeLeadPoint)];
            int num = Enumerable.Count(list, candidate => candidate.GetType() == typeof(MarkingShapeLeadPoint));
            int piercingCount = list.Count - leadPoints.Count - num;
            foreach (LeadPoint item in leadPoints)
            {
                if (item is AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint)
                {
                    piercingCount += autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints.Count;
                }
                else if (item is MicroJointCloseShapeLeadPoint microJointCloseShapeLeadPoint)
                {
                    piercingCount += microJointCloseShapeLeadPoint.MicroJointLeadPoints.Count;
                }
                else if (item is CutEdgeNotCutEdgeCloseShapeLeadPoint cutEdgeNotCutEdgeCloseShapeLeadPoint)
                {
                    piercingCount += cutEdgeNotCutEdgeCloseShapeLeadPoint.CutEdgeNotCutEdgeLeadPoints.Count;
                }
            }
            return piercingCount;
        }

        private static TimeSpan PartCuttingTime(CamCanvas camCanvas, SinglePartInfo singlePartInfo, Configuration configuration, ToolPath toolPath, ReportMaterialInfo material, out Utils.PerimeterDetail perimeterDetail)
        {
            double num = material.PierceSeconds;
            double cuttingSpeed = material.CuttingSpeed;
            double rapidSpeed = material.RapidSpeed;
            double travelSpeed = material.TravelSpeed;
            if (singlePartInfo.Part is not CAMShapeTool camShape || singlePartInfo.RealPart is not CAMShapeTool realPart)
            {
                perimeterDetail = new Utils.PerimeterDetail();
                return TimeSpan.Zero;
            }
            List<LeadPoint> list = toolPath.Skip(1).ToList().FindAll(candidate =>
                candidate.CamShape is CAMShapeTool leadCamShape &&
                (leadCamShape.Id == camShape.Id || string.Equals(leadCamShape.Data?.ToString(), camShape.Data?.ToString(), StringComparison.Ordinal)));
            List<LeadPoint>? leadPoints = null;
            if (list.Count > 0 && list[0].CamShape is CAMShapeTool otherCamShape)
            {
                List<LeadPoint> all = list.FindAll(candidate => candidate.RequireCamShape().UniqueID == otherCamShape.UniqueID);
                leadPoints = [];
                foreach (LeadPoint item in all)
                {
                    if (item is MicroJointCloseShapeLeadPoint microJointCloseShapeLeadPoint)
                    {
                        leadPoints.AddRange(microJointCloseShapeLeadPoint.MicroJointLeadPoints);
                    }
                    else if (item is AutoOrderedCommonCutCloseShapeLeadPoint otherAutoOrderedCommonCutCloseShapeLeadPoint)
                    {
                        leadPoints.AddRange(otherAutoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints);
                    }
                    else if (item is CutEdgeNotCutEdgeCloseShapeLeadPoint cutEdgeNotCutEdgeCloseShapeLeadPoint)
                    {
                        leadPoints.AddRange(cutEdgeNotCutEdgeCloseShapeLeadPoint.CutEdgeNotCutEdgeLeadPoints);
                    }
                    else
                    {
                        leadPoints.Add(item);
                    }
                }
            }
            int piercingCount = leadPoints?.Where(candidate => candidate is not MarkingShapeLeadPoint and not OpenShapeLeadPoint).Count() ?? (camShape.CAMShapeParam.ClosedShapeInnerObjects.Count + 1);
            double innerLeadInLength = configuration.DefaultLeadSettings.IsInnerLeadInAsArcSelected ? configuration.DefaultLeadSettings.InnerLeadInArcLength : configuration.DefaultLeadSettings.InnerLeadInLength;
            double innerLeadOutLength = configuration.DefaultLeadSettings.IsInnerLeadOutAsArcSelected ? configuration.DefaultLeadSettings.InnerLeadOutArcLength : configuration.DefaultLeadSettings.InnerLeadOutLength;
            double outerLeadInLength = configuration.DefaultLeadSettings.IsOuterLeadInAsArcSelected ? configuration.DefaultLeadSettings.OuterLeadInArcLength : configuration.DefaultLeadSettings.OuterLeadInLength;
            double outerLeadOutLength = configuration.DefaultLeadSettings.IsOuterLeadOutAsArcSelected ? configuration.DefaultLeadSettings.OuterLeadOutArcLength : configuration.DefaultLeadSettings.OuterLeadOutLength;
            double totalLeadLength = innerLeadInLength + innerLeadOutLength + outerLeadInLength + outerLeadOutLength;
            TimeSpan ts = TimeSpan.FromSeconds((num * piercingCount) + (totalLeadLength / cuttingSpeed * 60.0));
            TimeSpan timeSpan = TimeSpan.FromMinutes(0.0);
            if (leadPoints == null || leadPoints.Count == 0)
            {
                List<ConnectedPartInfo> connectedPartInfoFromSinglePart = PartPanelHelper.GetConnectedPartInfoFromSinglePart(camCanvas, singlePartInfo);
                List<LeadPoint> otherLeadPoints = [];
                connectedPartInfoFromSinglePart.ForEach(connectedPartInfo =>
                {
                    otherLeadPoints.AddRange([.. from candidate in toolPath.Skip(1).ToList()
                                     where candidate.CamShape != null && candidate.RequireCamShape().Id == connectedPartInfo.RequirePart().Id
                                     select candidate]);
                });
                if (otherLeadPoints.Count == 0)
                {
                    List<LeadPoint> thirdLeadPoints = [.. toolPath.Where(candidate => candidate is AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint && autoOrderedCommonCutCloseShapeLeadPoint.IsSliceCut)];
                    if (thirdLeadPoints == null || thirdLeadPoints.Count == 0)
                    {
                        perimeterDetail = new Utils.PerimeterDetail();
                        return default;
                    }
                    bool flag = false;
                    foreach (LeadPoint otherLeadPoint in thirdLeadPoints)
                    {
                        if (otherLeadPoint is AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint && (autoOrderedCommonCutCloseShapeLeadPoint.PartQtyDetails == null || autoOrderedCommonCutCloseShapeLeadPoint.PartQtyDetails.Any(pair => pair.Key == camShape.Id)))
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
            timeSpan = TimeSpan.FromMinutes(TravelDistance(leadInPoint, leadPoints) / travelSpeed);
            double markingPerimeter = perimeterDetail.MarkingPerimeter;
            TimeSpan ts2 = TimeSpan.FromMinutes(markingPerimeter / rapidSpeed);
            double openPerimeter = perimeterDetail.OpenPerimeter;
            TimeSpan ts3 = TimeSpan.FromMinutes(openPerimeter / cuttingSpeed);
            return TimeSpan.FromMinutes(perimeterDetail.CuttingPerimeter / cuttingSpeed).Add(ts).Add(timeSpan)
                .Add(ts2)
                .Add(ts3);
        }

        private static TimeSpan ToolPathCuttingTime(ToolPath toolPath, double cuttingSpeed, out int timedCount)
        {
            double num = 0.0;
            timedCount = 0;
            int countedContours = 0;
            TimeSpan result = TimeSpan.Zero;
            ExportEssiCommand generateEssiCommandV = new();
            List<LeadPoint> list = [.. from candidate in toolPath.Skip(1)
                                    where candidate.GetType() != typeof(MarkingShapeLeadPoint)
                                    select candidate];
            if (list == null)
            {
                return result;
            }
            foreach (LeadPoint item in list)
            {
                double perimeter = 0.0;
                if (item is MicroJointCloseShapeLeadPoint microJointCloseShapeLeadPoint)
                {
                    foreach (MicroJointLeadPoint microJointLeadPoint in microJointCloseShapeLeadPoint.MicroJointLeadPoints)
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
                        countedContours++;
                    }
                    double value = perimeter / cuttingSpeed * 60.0;
                    TimeSpan ts = TimeSpan.FromSeconds(value);
                    result = result.Add(ts);
                    continue;
                }
                if (item is CutEdgeNotCutEdgeCloseShapeLeadPoint cutEdgeNotCutEdgeCloseShapeLeadPoint)
                {
                    foreach (CutEdgeNotCutEdgeLeadPoint cutEdgeNotCutEdgeLeadPoint in cutEdgeNotCutEdgeCloseShapeLeadPoint.CutEdgeNotCutEdgeLeadPoints)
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
                        countedContours++;
                    }
                    double contourSeconds = perimeter / cuttingSpeed * 60.0;
                    TimeSpan ts2 = TimeSpan.FromSeconds(contourSeconds);
                    result = result.Add(ts2);
                    continue;
                }
                if (item is AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint)
                {
                    foreach (AutoOrderedCommonCutLeadPoint autoOrderedCommonCutLeadPoint in autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints)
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
                        countedContours++;
                    }
                    double holeSeconds = perimeter / cuttingSpeed * 60.0;
                    TimeSpan ts3 = TimeSpan.FromSeconds(holeSeconds);
                    result = result.Add(ts3);
                    continue;
                }
                if (item.GetType() == typeof(OpenShapeLeadPoint))
                {
                    countedContours++;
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
                        double angle = bevelLeadPoint.Type == BevelCuttingType.Bottom ? bevel.BottomAngle : bevel.TopAngle;
                        double bevelCuttingSpeed = BevelOffset.GetBevelCuttingSpeed(angle, sheetThicknessBasedOnCurrentCuttingSequence);
                        double bevelSeconds = perimeter / bevelCuttingSpeed * 60.0;
                        TimeSpan ts4 = TimeSpan.FromSeconds(bevelSeconds);
                        result = result.Add(ts4);
                        countedContours++;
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
                    double otherSheetThicknessBasedOnCurrentCuttingSequence = BevelShapeHelper.GetSheetThicknessBasedOnCurrentCuttingSequence(shape.Bevel, item.Type, item.GetCuttingSequence());
                    if (generateEssiCommandV.MaterialThicknessDetails == null)
                    {
                        generateEssiCommandV.LoadMaterialThicknessDetails();
                    }
                    double bevelCuttingSpeedForSide = generateEssiCommandV.GetBevelCuttingSpeedForSide(otherSheetThicknessBasedOnCurrentCuttingSequence);
                    double sideBevelSeconds = perimeter / bevelCuttingSpeedForSide * 60.0;
                    TimeSpan ts5 = TimeSpan.FromSeconds(sideBevelSeconds);
                    result = result.Add(ts5);
                }
                else
                {
                    double markingSeconds = perimeter / cuttingSpeed * 60.0;
                    TimeSpan ts6 = TimeSpan.FromSeconds(markingSeconds);
                    result = result.Add(ts6);
                }
                countedContours++;
            }
            timedCount = countedContours;
            return result;
        }

        private static double ToolPathTravelDistance(UnitPoint unitPoint, ToolPath toolPath)
        {
            List<LeadPoint> leadPoints = [.. toolPath.Skip(1)];
            return TravelDistance(unitPoint, leadPoints);
        }

        private static double TravelDistance(UnitPoint unitPoint, List<LeadPoint> leadPoints)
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

        private static void SaveSheetImage(CamCanvas canvas, string path, PdfExportSettings settings)
        {
            Configuration configuration = Configuration.GetConfiguration();
            SizeF sheetSize = new(configuration.SheetWidth, configuration.SheetHeight);
            using Bitmap bitmap = StaticCanvas.GetBitmapImageFromCamShapesForPdf(canvas,
                new Avalonia.Size(1270, 530), sheetSize, settings, showDimensions: true);
            bitmap.Save(path, new JpegBitmapEncoderOptions { Quality = 90 });
        }

        private static List<string> SavePartImages(List<IPartInfo> parts, bool fill,
            ShortIdMap indices, string? filePrefix = null)
        {
            List<string> paths = [];
            foreach (CAMShapeTool part in parts.Select(info => info.Part).Cast<CAMShapeTool>())
            {
                string name = filePrefix + indices.GetShortId(part.Id);
                string path = Path.Combine(ApplicationPaths.TempPreviewImagesDirectory, name + ".png");
                using Bitmap bitmap = StaticCanvas.GetBitmapImageFromCamShapeForPdf(part, new Avalonia.PixelSize(50, 50), fill);
                bitmap.Save(path, new JpegBitmapEncoderOptions { Quality = 90 });
                paths.Add(path);
            }
            return paths;
        }

        private static string DescribeCircleDiameters(CAMShapeTool camShape)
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
                List<double> list = [.. (from circle in source
                                     orderby PointHelper.Distance(unitPoint, circle.CircleParam.CenterPoint, isRounded: true) descending
                                     select (circle.CircleParam.Radius * 2.0).Round(2)).Distinct()];
                return list.Count > 0
                    ? text + list.Select(diameter => "Ø" + diameter).Aggregate((combined, next) => combined + " " + next)
                    : text;
            }
            return text;
        }

        private static string AppendWithSpace(string text, string suffix)
        {
            return string.Concat(text, " " + suffix);
        }

        private static string AppendInParentheses(string text, string suffix)
        {
            return string.Concat(text, " (" + suffix + ")");
        }

        private static string? Localized(string key)
        {
            return resourceManager.GetString(key, Thread.CurrentThread.CurrentUICulture);
        }

        internal static PdfHelper.NestedSheetSummary GetJobSummary(NestingReport nestingReport)
        {
            PdfHelper.NestedSheetSummary nestedSheetSummary = new();
            double num = 0.0;
            TimeSpan totalPartCuttingTime = default;
            double totalCuttingLength = 0.0;
            TimeSpan totalPiercingTime = default;
            TimeSpan totalLeadInOutTime = default;
            TimeSpan totalRapidTraverseTime = default;
            double totalCuttingPathLength = 0.0;
            TimeSpan totalExraCuttingLoopTime = default;
            TimeSpan totalExraCuttingMicroJointTime = default;
            TimeSpan totalExraCuttingCommonLinesTime = default;
            TimeSpan totalExraCuttingMarkingTime = default;
            TimeSpan totalCuttingTime = default;
            ArgumentNullException.ThrowIfNull(nestingReport);
            for (int i = 0; i < nestingReport.Content.Count; i++)
            {
                NestingReportSheet nestingReportSheet = nestingReport.Content[i];
                double roundedPartsWeight = nestingReportSheet.TotalPartsWeight.Round(2);
                double roundedWasteWeight = nestingReportSheet.TotalWasteWeight.Round(2);
                double partsWeight = roundedPartsWeight;
                double wasteWeight = roundedWasteWeight;
                double reusableWeight = nestingReportSheet.SheetWeight.Round(2) - partsWeight - wasteWeight;
                double sheetTotalWeight = partsWeight + reusableWeight + wasteWeight;
                nestedSheetSummary.TotalSheetsPiericing += nestingReportSheet.PiercingNo * nestingReportSheet.SheetRepeatCount;
                nestedSheetSummary.TotalWasteSheetsWeight += roundedWasteWeight * nestingReportSheet.SheetRepeatCount;
                nestedSheetSummary.TotalSheetsWeight += sheetTotalWeight * nestingReportSheet.SheetRepeatCount;
                nestedSheetSummary.TotalReusableSheetsWeight += reusableWeight * nestingReportSheet.SheetRepeatCount;
                nestedSheetSummary.TotalUsedSheets += nestingReportSheet.SheetRepeatCount;
                num += nestingReportSheet.TotalPartsWeight.Round(2) * nestingReportSheet.SheetRepeatCount;
                totalCuttingLength += nestingReportSheet.CuttingLength * nestingReportSheet.SheetRepeatCount;
                totalCuttingPathLength += nestingReportSheet.CuttingLength * nestingReportSheet.SheetRepeatCount;
                double value = nestingReportSheet.TotalCuttingTime.TotalSeconds - nestingReportSheet.ExtraTime.CommonIgnoreLinesCuttingTime.TotalSeconds - nestingReportSheet.ExtraTime.CommonConsiderLinesCuttingTime.TotalSeconds - nestingReportSheet.ExtraTime.MicroJointCuttingTime.TotalSeconds - nestingReportSheet.ExtraTime.NotCutEdgesCuttingTime.TotalSeconds;
                TimeSpan otherTimeSpan = TimeSpan.FromSeconds(value);
                nestedSheetSummary.TotalMarkingCuttingLength += nestingReportSheet.MarkingCuttingLength * nestingReportSheet.SheetRepeatCount;
                DisplayTimeDetails displayTimeDetails = new(nestingReportSheet.PiercingTime, nestingReportSheet.LeadInLeadOutTime, otherTimeSpan, nestingReportSheet.RapidTraversingTime, nestingReportSheet.ExtraTime.LoopsCuttingTime, nestingReportSheet.ExtraTime.MicroJointCuttingTime, nestingReportSheet.ExtraTime.CommonConsiderLinesCuttingTime, nestingReportSheet.MarkingTime);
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
