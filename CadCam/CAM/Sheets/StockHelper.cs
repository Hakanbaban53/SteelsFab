using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.Remnants;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System.Diagnostics;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using SteelsFab.Data.Providers;
using MessageBoxButtons = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxIcon;
using MessageBoxResult = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxResult;
using SteelsFab.Data.Storage;
using SkiaSharp;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.CAM.Sheets
{
    internal static class StockHelper
    {
        public class DummyUsedSheetInfo
        {
            private RectangleF rectangleF;

            public RectangleF SheetRectangle
            {
                get => rectangleF;
                set => rectangleF = value;
            }

            public List<CloseShapeTool> ReusableCloseShapes { get; set; } = [];

            public List<StockUsedSheetInfo> LatestStockUsedSheetInfos { get; set; } = [];

            public StockUsedSheetInfo? OldStockUsedSheetInfo { get; set; }

            public List<TextMarkTool>? RemnantMarkingTextInfos { get; set; }
        }

        public static void SaveStockManager(StockManager stockManager0)
        {
            _ = SerializationHelper.XmlSerialize(StockFile.From(stockManager0.StockSheetInfos), UserSettingsPaths.LegacySheetStock);
            if (!StockManager.IsStable)
            {
                StockManager.IsStable = true;
            }
        }

        public static StockManager? GetStockManager()
        {
            if (!File.Exists(UserSettingsPaths.LegacySheetStock))
            {
                return null;
            }
            StockFile? file = SerializationHelper.XmlDeserialize<StockFile>(UserSettingsPaths.LegacySheetStock);
            if (file == null)
            {
                return null;
            }
            StockManager stockManager = new();
            foreach (StockFileSheet sheet in file.StockSheetInfos)
            {
                stockManager.AddStockSheet(sheet.ToSheet());
            }
            StockManager.Validate();
            return stockManager;
        }

        public static List<UsedPortionTool> CreateUsedPortionTools(StockUsedSheetInfo stockUsedSheetInfo0)
        {
            ArgumentNullException.ThrowIfNull(stockUsedSheetInfo0);
            return stockUsedSheetInfo0.UsedPortionInfo?.GetUsedPortionTools() ?? [];
        }

        public static StockUsedPortionInfo CreateUsedPortionInfo(IReadOnlyList<UsedPortionTool> usedPortions)
        {
            return StockUsedPortionInfo.CreateNew([.. usedPortions.SelectMany(usedPortionTool_0 => usedPortionTool_0.UsedIDrawObjs.Select(drawObject => drawObject.Clone()))], [.. usedPortions.Select(usedPortionTool_0 =>
            {
                List<UnitPoint> list = [.. usedPortionTool_0.CAMShapeParam.RequireClosedShapeOuterLayer().GetPolylinePoints(isAllPoints: true)];
                list.Reverse();
                return list;
            })]);
        }

        public static StockUsedPortionInfo CreateUsedPortionInfo(IReadOnlyList<List<UnitPoint>> unitPoints, IReadOnlyList<IDrawObject> drawObjects)
        {
            return StockUsedPortionInfo.CreateNew(drawObjects, unitPoints);
        }

        private static List<IDrawObject>? Smethod2(List<IDrawObject>? drawObjects, CloseShapeTool closeShape)
        {
            if (drawObjects != null && closeShape != null)
            {
                List<IDrawObject> list = [];
                {
                    foreach (IDrawObject item in drawObjects.ToList())
                    {
                        UnitPoint unitPoint_ = item.ShapeParam.Points[0];
                        if (closeShape.IsPointInside(unitPoint_))
                        {
                            list.Add(item.Clone());
                            _ = drawObjects.Remove(item);
                        }
                    }
                    return list;
                }
            }
            return null;
        }

        private static bool Smethod3(CamCanvas camCanvas, SaveRemnantInput saveRemnantInput)
        {
            StockUsedPortionInfo usedPortionInfo = saveRemnantInput.UsedPortionInfo
                ?? throw new ArgumentException("Used portion information is required.", nameof(saveRemnantInput));
            RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(usedPortionInfo.UsedSheetDrawObjs.ToList());
            StockUsedSheetInfo stockUsedSheetInfo = new()
            {
                MeasurementUnit = camCanvas.ConfigurationSettings.MeasurementUnit
            };
            StockUsedSheetInfo stockUsedSheetInfo2 = stockUsedSheetInfo;
            Configuration configurationSettings = camCanvas.ConfigurationSettings;
            Dictionary<int, string> machineMastersMachineNames = MachineMasterDataProvider.GetMachineMastersMachineNames();
            int machineId = configurationSettings.MachineId;
            if (machineId <= 0)
            {
                machineId = stockUsedSheetInfo2.MachineId;
            }
            if (machineMastersMachineNames.TryGetValue(machineId, out string? value))
            {
                stockUsedSheetInfo2.MachineName = value;
            }
            stockUsedSheetInfo2.MachineId = machineId;
            MaterialMasterDataProvider materialMasterDataProvider = MaterialMasterDataProvider.Instance;
            Dictionary<int, string> materialMasterByMachineId = materialMasterDataProvider.GetMaterialMasterByMachineId(machineId);
            if (materialMasterByMachineId.TryGetValue(configurationSettings.MaterialId, out string? materialName))
            {
                stockUsedSheetInfo2.MaterialName = materialName;
            }
            stockUsedSheetInfo2.MaterialId = configurationSettings.MaterialId;
            MaterialThicknessDataProvider materialThicknessDataProvider = MaterialThicknessDataProvider.Instance;
            Dictionary<int, double> materialThicknessValue = materialThicknessDataProvider.GetMaterialThicknessValue(configurationSettings.MaterialThicknessId);
            if (materialThicknessValue.Count > 0)
            {
                stockUsedSheetInfo2.MaterialThickness = materialThicknessValue.Values.First();
            }
            stockUsedSheetInfo2.MaterialThicknessId = configurationSettings.MaterialThicknessId;
            stockUsedSheetInfo2.Code = saveRemnantInput.Code;
            stockUsedSheetInfo2.Date = DateTime.Now;
            stockUsedSheetInfo2.Quantity = camCanvas.CurrentSheetReplicateCount;
            stockUsedSheetInfo2.UserData = saveRemnantInput.UserData;
            stockUsedSheetInfo2.Height = saveRemnantInput.Height;
            stockUsedSheetInfo2.Width = saveRemnantInput.Width;
            StockUsedPortionInfo stockUsedPortionInfo = CreateUsedPortionInfo(usedPortionInfo.UsedSheetPoints, [.. usedPortionInfo.UsedSheetDrawObjs]);
            _ = StockUsedPortionInfo.Save();
            stockUsedSheetInfo2.UsedPortionInfo = stockUsedPortionInfo;
            stockUsedSheetInfo2.RemainingSheetWidth = Math.Round(boundingRectangle.Width, 2);
            stockUsedSheetInfo2.RemainingSheetHeight = Math.Round(boundingRectangle.Height, 2);
            stockUsedSheetInfo2.RemnantMarkingTexts = saveRemnantInput.RemnantMarkTextInfos;
            StockManager.Current.AddStockSheet(stockUsedSheetInfo2);
            return true;
        }

        private static bool Smethod4(CamCanvas camCanvas, SaveRemnantInput saveRemnantInput, StockSheetInfo stockSheetInfo)
        {
            StockUsedPortionInfo usedPortionInfo = saveRemnantInput.UsedPortionInfo
                ?? throw new ArgumentException("Used portion information is required.", nameof(saveRemnantInput));
            RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(usedPortionInfo.UsedSheetDrawObjs.ToList());
            StockUsedSheetInfo stockUsedSheetInfo = new()
            {
                MeasurementUnit = camCanvas.ConfigurationSettings.MeasurementUnit
            };
            StockUsedSheetInfo stockUsedSheetInfo2 = stockUsedSheetInfo;
            Dictionary<int, string> machineMastersMachineNames = MachineMasterDataProvider.GetMachineMastersMachineNames();
            if (machineMastersMachineNames.TryGetValue(stockSheetInfo.MachineId, out string? value))
            {
                stockUsedSheetInfo2.MachineName = value;
            }
            stockUsedSheetInfo2.MachineId = stockSheetInfo.MachineId;
            MaterialMasterDataProvider materialMasterDataProvider = MaterialMasterDataProvider.Instance;
            Dictionary<int, string> materialMasterByMachineId = materialMasterDataProvider.GetMaterialMasterByMachineId(stockSheetInfo.MachineId);
            if (materialMasterByMachineId.TryGetValue(stockSheetInfo.MaterialId, out string? materialName))
            {
                stockUsedSheetInfo2.MaterialName = materialName;
            }
            stockUsedSheetInfo2.MaterialId = stockSheetInfo.MaterialId;
            MaterialThicknessDataProvider materialThicknessDataProvider = MaterialThicknessDataProvider.Instance;
            Dictionary<int, double> materialThicknessValue = materialThicknessDataProvider.GetMaterialThicknessValue(stockSheetInfo.MaterialThicknessId);
            if (materialThicknessValue.Count > 0)
            {
                stockUsedSheetInfo2.MaterialThickness = materialThicknessValue.Values.First();
            }
            stockUsedSheetInfo2.MaterialThicknessId = stockSheetInfo.MaterialThicknessId;
            stockUsedSheetInfo2.Code = saveRemnantInput.Code;
            stockUsedSheetInfo2.Date = DateTime.Now;
            stockUsedSheetInfo2.Quantity = camCanvas.CurrentSheetReplicateCount;
            stockUsedSheetInfo2.UserData = saveRemnantInput.UserData;
            stockUsedSheetInfo2.Height = saveRemnantInput.Height;
            stockUsedSheetInfo2.Width = saveRemnantInput.Width;
            StockUsedPortionInfo stockUsedPortionInfo = CreateUsedPortionInfo(usedPortionInfo.UsedSheetPoints, [.. usedPortionInfo.UsedSheetDrawObjs]);
            _ = StockUsedPortionInfo.Save();
            stockUsedSheetInfo2.UsedPortionInfo = stockUsedPortionInfo;
            stockUsedSheetInfo2.RemainingSheetWidth = Math.Round(boundingRectangle.Width, 2);
            stockUsedSheetInfo2.RemainingSheetHeight = Math.Round(boundingRectangle.Height, 2);
            StockManager.Current.AddStockSheet(stockUsedSheetInfo2);
            return true;
        }

        public static bool SaveStockUsedSheet(CamCanvas wpfcamCanvas0, SaveRemnantInput saveRemnantInput0)
        {
            ArgumentNullException.ThrowIfNull(wpfcamCanvas0);
            ArgumentNullException.ThrowIfNull(saveRemnantInput0);
            ArgumentNullException.ThrowIfNull(saveRemnantInput0.UsedPortionInfo);
            if (!Smethod3(wpfcamCanvas0, saveRemnantInput0))
            {
                return false;
            }
            StockManager.Current.Save();
            return true;
        }

        public static bool SaveStockUsedSheet(CamCanvas wpfcamCanvas0, SaveRemnantInput saveRemnantInput0, StockSheetInfo stockSheetInfo0)
        {
            ArgumentNullException.ThrowIfNull(wpfcamCanvas0);
            ArgumentNullException.ThrowIfNull(saveRemnantInput0);
            ArgumentNullException.ThrowIfNull(stockSheetInfo0);
            ArgumentNullException.ThrowIfNull(saveRemnantInput0.UsedPortionInfo);
            if (!Smethod4(wpfcamCanvas0, saveRemnantInput0, stockSheetInfo0))
            {
                return false;
            }
            StockManager.Current.Save();
            return true;
        }

        public static int GetNewStockSheetId()
        {
            if (!StockManager.IsStable)
            {
                return 1;
            }
            StockManager current = StockManager.Current;
            return current.StockSheetInfos.Count == 0
                ? 1
                : current.StockSheetInfos.Max(stockSheetInfo => stockSheetInfo.StockSheetInfoId) + 1;
        }

        public static StockSheetInfo? FindStockSheetInfo(int stockSheetId)
        {
            return stockSheetId <= 0 ? null : StockManager.Current.FindStockSheetInfo(stockSheetId);
        }

        public static void UpdateSheetStock(CamCanvas wpfcamCanvas0, bool bool0)
        {
            ArgumentNullException.ThrowIfNull(wpfcamCanvas0);
            List<SheetInfo> sheets = GetSheetsPendingStockUpdate(wpfcamCanvas0, bool0);
            if (sheets.Count == 0)
            {
                return;
            }

            string title = CommonFunction.GetUIMessage("UPDATE_SHEET_STOCK");
            MessageBoxResult answer = Common.ShowMessage(CommonFunction.GetUIMessage("DO_YOU_WANT_TO_UPDATE_SHEET_STOCK_QUANTITY_IN_DATABASE"), title, MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            bool deduct = answer == MessageBoxResult.Yes;
            if (deduct)
            {
                DeductSheetStock(wpfcamCanvas0, sheets);
            }

            _ = Common.ShowMessage(StockUpdateMessage(deduct), title, MessageBoxButtons.Ok, MessageBoxIcon.Information);
        }

        internal static List<SheetInfo> GetSheetsPendingStockUpdate(CamCanvas canvas, bool currentSheetOnly)
        {
            List<SheetInfo> sheets = [];
            if (currentSheetOnly)
            {
                if (SheetHelper.LoadSheet(canvas.CurrentSheetName, out SheetInfo? sheet) && sheet.StockSheetId > -1 && !sheet.IsStockSheetQtyUpdated)
                {
                    sheets.Add(sheet);
                }

                return sheets;
            }

            foreach (string fileName in canvas.MultiSheetFileNames)
            {
                if (!SheetHelper.LoadSheet(fileName, out SheetInfo? sheet))
                {
                    return [];
                }

                if (sheet.StockSheetId != -1 && !sheet.IsStockSheetQtyUpdated)
                {
                    sheets.Add(sheet);
                }
            }
            return sheets;
        }

        internal static void DeductSheetStock(CamCanvas canvas, List<SheetInfo> sheets)
        {
            StockManager.Current.UpdateSheetInfo(sheets);
            foreach (SheetInfo sheet in sheets)
            {
                sheet.IsStockSheetQtyUpdated = true;
                _ = SheetHelper.SaveSheet(sheet);
            }
            canvas.IsStockSheetQtyUpdated = true;
        }

        internal static string StockUpdateMessage(bool deducted)
        {
            return CommonFunction.GetUIMessage(deducted
            ? "SHEET_QUANTITY_IS_DEDUCTED_FROM_STOCK_MANAGEMENT"
            : "SHEET_QUANTITY_IS_NOT_DEDUCTED_FROM_STOCK_MANAGEMENT");
        }

        internal static DummyUsedSheetInfo? Smethod7(CamCanvas camCanvas)
        {
            if (camCanvas.DataModel.ActiveDrawingObjects.Count == 0)
            {
                return null;
            }
            if (camCanvas.RemnantShapes == null)
            {
                return null;
            }
            List<UsedPortionTool> list = [.. from usedPortionTool_0 in camCanvas.DataModel.InformerDrawingObjects.OfType<UsedPortionTool>()
                                          select (UsedPortionTool)usedPortionTool_0.Clone()];
            List<RemnantHelper.RemnantCandidate>? remnantCandidates = RemnantHelper.Smethod19(camCanvas.CanvasRect, [.. camCanvas.GetCamShapes()], camCanvas.RemnantShapes, list);
            if (remnantCandidates != null && remnantCandidates.Count != 0)
            {
                List<IDrawObject> drawObjects = [.. camCanvas.GetCamShapes().SelectMany(camShape => camShape.GetDrawingObjects())];
                List<CloseShapeTool> reusableCloseShapes = [];
                List<StockUsedSheetInfo> latestStockUsedSheetInfos = [];
                for (int num = 0; num < remnantCandidates.Count; num++)
                {
                    RemnantHelper.RemnantCandidate @class = remnantCandidates[num];
                    List<RemnantHelper.RemnantCandidate>? otherRemnantCandidates = Smethod8(@class, remnantCandidates);
                    List<CloseShapeTool> closeShapes = @class.List_0;
                    CloseShapeTool closeShapeTool_ = @class.CloseShapeTool_0;
                    if (closeShapes == null || closeShapeTool_ == null)
                    {
                        continue;
                    }
                    RectangleF boundingBox = closeShapeTool_.BoundingBox;
                    List<UsedPortionTool> usedPortions = [];
                    List<UsedPortionTool>? otherUsedPortions = Smethod10(closeShapes, drawObjects);
                    if (otherUsedPortions != null)
                    {
                        usedPortions.AddRange(otherUsedPortions);
                    }
                    StockUsedSheetInfo stockUsedSheetInfo = new()
                    {
                        MeasurementUnit = camCanvas.ConfigurationSettings.MeasurementUnit,
                        UsedPortionInfo = CreateUsedPortionInfo(usedPortions),
                        Height = boundingBox.Height.Round(2),
                        Width = boundingBox.Width.Round(2),
                        RemainingSheetBoundingBox = boundingBox
                    };
                    StockUsedSheetInfo stockUsedSheetInfo2 = stockUsedSheetInfo;
                    latestStockUsedSheetInfos.Add(stockUsedSheetInfo2);
                    reusableCloseShapes.Add(closeShapeTool_);
                    if (otherRemnantCandidates != null && otherRemnantCandidates.Count > 0)
                    {
                        otherRemnantCandidates.ForEach(class2260_0 =>
                        {
                            _ = remnantCandidates.Remove(class2260_0);
                        });
                    }
                    if (camCanvas.RemanantMarkingTexts.IsNullOrEmpty())
                    {
                        continue;
                    }
                    stockUsedSheetInfo2.RemnantMarkingTexts = [];
                    foreach (TextMarkTool remanantMarkingText in camCanvas.RemanantMarkingTexts)
                    {
                        RemnantTextMarkInfo remnantTextMarkInfo = new()
                        {
                            TextInputParameter = remanantMarkingText.TextMarkToolParam.TextInputParameter ?? throw new UnreachableException("TextInputParameter has no value."),
                            Location = remanantMarkingText.TextMarkToolParam.Location
                        };
                        RemnantTextMarkInfo item = remnantTextMarkInfo;
                        stockUsedSheetInfo2.RemnantMarkingTexts.Add(item);
                    }
                }
                StockUsedSheetInfo? oldStockUsedSheetInfo = null;
                if (list != null && list.Count > 0)
                {
                    using SKPath remaining = ShapeClippingHelper.Rectangle(new Avalonia.Rect(0, -camCanvas.Height,
                        camCanvas.Width, camCanvas.Height));
                    foreach (UsedPortionTool usedPortion in list)
                    {
                        using SKPath cut = ShapeClippingHelper.CreatePath(CanvasContour.DescribeCadContours(usedPortion.CAMShapeParam.RequireClosedShapeOuterLayer()));
                        ShapeClippingHelper.Exclude(remaining, cut);
                    }
                    SKRect bounds = remaining.TightBounds;
                    RectangleF rectangleF2 = new(bounds.Left, -bounds.Bottom, bounds.Width, bounds.Height);
                    UnitPoint unitPoint = new UnitPoint(0.0, 0.0) - new UnitPoint(rectangleF2.Left.RoundToThreePrecision(), rectangleF2.Top.RoundToThreePrecision());
                    List<UsedPortionTool> thirdUsedPortions = [.. list];
                    for (int num2 = 0; num2 < thirdUsedPortions.Count; num2++)
                    {
                        UsedPortionTool usedPortionTool = thirdUsedPortions[num2];
                        if (usedPortionTool.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects.FirstOrDefault() is not PolyLineTool polyLineTool)
                        {
                            continue;
                        }
                        List<UnitPoint> polylinePoints = polyLineTool.PolyLineParam.PolylinePoints;
                        int count = polylinePoints.Count;
                        for (int num3 = 0; num3 < polylinePoints.Count; num3++)
                        {
                            UnitPoint value = polylinePoints[num3];
                            value += unitPoint;
                            if (value.Y < 0.0)
                            {
                                value.Y = 0.0;
                            }
                            polylinePoints[num3] = value;
                            if (value.X.LessThanInP4(0.0))
                            {
                                polylinePoints.RemoveAt(num3);
                                num3--;
                            }
                            else
                            {
                                polylinePoints[num3] = value;
                            }
                        }
                        if (count > polylinePoints.Count && polylinePoints.Count > 1)
                        {
                            UnitPoint otherUnitPoint = polylinePoints.First();
                            UnitPoint thirdUnitPoint = polylinePoints.Last();
                            if (otherUnitPoint.X > thirdUnitPoint.X)
                            {
                                polylinePoints.Reverse();
                                otherUnitPoint = polylinePoints.First();
                                thirdUnitPoint = polylinePoints.Last();
                            }
                            if (!otherUnitPoint.X.EqualsInPrecision4(0.0))
                            {
                                polylinePoints.Insert(0, new UnitPoint(0.0, otherUnitPoint.YWhole));
                            }
                            if (!thirdUnitPoint.X.EqualsInPrecision4(0.0))
                            {
                                polylinePoints.Add(new UnitPoint(0.0, thirdUnitPoint.YWhole));
                            }
                            polylinePoints.Add(polylinePoints.First());
                        }
                        usedPortionTool.CAMShapeParam.ClosedShapeOuterLayer = CloseShapeTool.CreateCloseShapeFromDrawObject(polyLineTool);
                        double num4 = 1.0 * CommonConstants.MMScan;
                        if (usedPortionTool.CAMShapeParam.RequireClosedShapeOuterLayer().BoundingBox.Area() < num4)
                        {
                            thirdUsedPortions.RemoveAt(num2);
                            num2--;
                        }
                    }
                    StockUsedSheetInfo stockUsedSheetInfo3 = new()
                    {
                        MeasurementUnit = camCanvas.ConfigurationSettings.MeasurementUnit,
                        UsedPortionInfo = CreateUsedPortionInfo(thirdUsedPortions),
                        Height = Math.Round(bounds.Height, 2),
                        Width = Math.Round(bounds.Width, 2)
                    };
                    oldStockUsedSheetInfo = stockUsedSheetInfo3;
                }
                if (!camCanvas.RemanantMarkingTexts.IsNullOrEmpty())
                {
                    _ = new RemnantTextMarkInfo();
                }
                DummyUsedSheetInfo dummyUsedSheetInfo = new()
                {
                    SheetRectangle = new RectangleF(0.0, 0.0, camCanvas.Width, camCanvas.Height),
                    ReusableCloseShapes = reusableCloseShapes,
                    LatestStockUsedSheetInfos = latestStockUsedSheetInfos,
                    OldStockUsedSheetInfo = oldStockUsedSheetInfo,
                    RemnantMarkingTextInfos = camCanvas.RemanantMarkingTexts
                };
                return dummyUsedSheetInfo;
            }
            return null;
        }

        private static List<RemnantHelper.RemnantCandidate>? Smethod8(RemnantHelper.RemnantCandidate class2260_0, List<RemnantHelper.RemnantCandidate> remnantCandidates)
        {
            if (class2260_0 != null && remnantCandidates != null && remnantCandidates.Count != 0 && remnantCandidates.Count != 1)
            {
                List<RemnantHelper.RemnantCandidate> list = [];
                {
                    foreach (RemnantHelper.RemnantCandidate item in remnantCandidates)
                    {
                        if (item != class2260_0)
                        {
                            ContourRelation intersectionDetail = class2260_0.CloseShapeTool_0.CompareContour(item.CloseShapeTool_0, 0.0);
                            if (intersectionDetail == ContourRelation.Overlaps)
                            {
                                list.Add(item);
                            }
                        }
                    }
                    return list;
                }
            }
            return null;
        }

        internal static List<UsedPortionTool>? Smethod10(List<CloseShapeTool> closeShapes, List<IDrawObject>? drawObjects)
        {
            List<UsedPortionTool> list = [];
            double num = 1.0 * CommonConstants.MMScan;
            for (int i = 0; i < closeShapes.Count; i++)
            {
                if (closeShapes[i].BoundingBox.Area() < num)
                {
                    closeShapes.RemoveAt(i);
                    i--;
                }
            }
            if (closeShapes.Count == 0)
            {
                return null;
            }
            foreach (CloseShapeTool item in closeShapes)
            {
                UsedPortionTool usedPortionTool = new();
                usedPortionTool.CAMShapeParam.ClosedShapeOuterLayer = item;
                List<IDrawObject>? otherDrawObjects = Smethod2(drawObjects, item);
                if (otherDrawObjects != null)
                {
                    usedPortionTool.UsedIDrawObjs.AddRange(otherDrawObjects);
                }
                usedPortionTool.UpdateShapeLocation();
                list.Add(usedPortionTool);
            }
            return list;
        }

    }
}
