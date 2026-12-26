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
        public class RemnantPreview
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

        public static void SaveStockManager(StockManager stockManager)
        {
            _ = SerializationHelper.XmlSerialize(StockFile.From(stockManager.StockSheetInfos), UserSettingsPaths.LegacySheetStock);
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

        public static List<UsedPortionTool> CreateUsedPortionTools(StockUsedSheetInfo stockUsedSheetInfo)
        {
            ArgumentNullException.ThrowIfNull(stockUsedSheetInfo);
            return stockUsedSheetInfo.UsedPortionInfo?.GetUsedPortionTools() ?? [];
        }

        public static StockUsedPortionInfo CreateUsedPortionInfo(IReadOnlyList<UsedPortionTool> usedPortions)
        {
            return StockUsedPortionInfo.CreateNew([.. usedPortions.SelectMany(portion => portion.UsedIDrawObjs.Select(drawObject => drawObject.Clone()))], [.. usedPortions.Select(portion =>
            {
                List<UnitPoint> list = [.. portion.CAMShapeParam.RequireClosedShapeOuterLayer().GetPolylinePoints(isAllPoints: true)];
                list.Reverse();
                return list;
            })]);
        }

        public static StockUsedPortionInfo CreateUsedPortionInfo(IReadOnlyList<List<UnitPoint>> unitPoints, IReadOnlyList<IDrawObject> drawObjects)
        {
            return StockUsedPortionInfo.CreateNew(drawObjects, unitPoints);
        }

        private static List<IDrawObject>? ExtractShapesInside(List<IDrawObject>? drawObjects, CloseShapeTool closeShape)
        {
            if (drawObjects != null && closeShape != null)
            {
                List<IDrawObject> list = [];
                foreach (IDrawObject item in drawObjects.ToList())
                {
                    UnitPoint point = item.ShapeParam.Points[0];
                    if (closeShape.IsPointInside(point))
                    {
                        list.Add(item.Clone());
                        _ = drawObjects.Remove(item);
                    }
                }
                return list;
            }
            return null;
        }

        private static void AddRemnantToStock(CamCanvas camCanvas, SaveRemnantInput saveRemnantInput, int machineId, int materialId,
            int materialThicknessId, List<RemnantTextMarkInfo>? markingTexts)
        {
            StockUsedPortionInfo usedPortionInfo = saveRemnantInput.UsedPortionInfo
                ?? throw new ArgumentException("Used portion information is required.", nameof(saveRemnantInput));
            RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(usedPortionInfo.UsedSheetDrawObjs.ToList());
            StockUsedSheetInfo remnant = new()
            {
                MeasurementUnit = camCanvas.ConfigurationSettings.MeasurementUnit
            };
            if (machineId <= 0)
            {
                machineId = remnant.MachineId;
            }
            if (MachineMasterDataProvider.GetMachineMastersMachineNames().TryGetValue(machineId, out string? machineName))
            {
                remnant.MachineName = machineName;
            }
            remnant.MachineId = machineId;
            if (MaterialMasterDataProvider.Instance.GetMaterialMasterByMachineId(machineId).TryGetValue(materialId, out string? materialName))
            {
                remnant.MaterialName = materialName;
            }
            remnant.MaterialId = materialId;
            Dictionary<int, double> thicknesses = MaterialThicknessDataProvider.Instance.GetMaterialThicknessValue(materialThicknessId);
            if (thicknesses.Count > 0)
            {
                remnant.MaterialThickness = thicknesses.Values.First();
            }
            remnant.MaterialThicknessId = materialThicknessId;
            remnant.Code = saveRemnantInput.Code;
            remnant.Date = DateTime.Now;
            remnant.Quantity = camCanvas.CurrentSheetReplicateCount;
            remnant.UserData = saveRemnantInput.UserData;
            remnant.Height = saveRemnantInput.Height;
            remnant.Width = saveRemnantInput.Width;
            StockUsedPortionInfo stockUsedPortionInfo = CreateUsedPortionInfo(usedPortionInfo.UsedSheetPoints, [.. usedPortionInfo.UsedSheetDrawObjs]);
            _ = StockUsedPortionInfo.Save();
            remnant.UsedPortionInfo = stockUsedPortionInfo;
            remnant.RemainingSheetWidth = Math.Round(boundingRectangle.Width, 2);
            remnant.RemainingSheetHeight = Math.Round(boundingRectangle.Height, 2);
            if (markingTexts != null)
            {
                remnant.RemnantMarkingTexts = markingTexts;
            }
            StockManager.Current.AddStockSheet(remnant);
        }

        public static bool SaveStockUsedSheet(CamCanvas canvas, SaveRemnantInput input)
        {
            ArgumentNullException.ThrowIfNull(canvas);
            ArgumentNullException.ThrowIfNull(input);
            ArgumentNullException.ThrowIfNull(input.UsedPortionInfo);
            Configuration settings = canvas.ConfigurationSettings;
            AddRemnantToStock(canvas, input, settings.MachineId, settings.MaterialId, settings.MaterialThicknessId, input.RemnantMarkTextInfos);
            StockManager.Current.Save();
            return true;
        }

        public static bool SaveStockUsedSheet(CamCanvas canvas, SaveRemnantInput input, StockSheetInfo stockSheetInfo)
        {
            ArgumentNullException.ThrowIfNull(canvas);
            ArgumentNullException.ThrowIfNull(input);
            ArgumentNullException.ThrowIfNull(stockSheetInfo);
            ArgumentNullException.ThrowIfNull(input.UsedPortionInfo);
            AddRemnantToStock(canvas, input, stockSheetInfo.MachineId, stockSheetInfo.MaterialId, stockSheetInfo.MaterialThicknessId, markingTexts: null);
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

        public static void UpdateSheetStock(CamCanvas canvas, bool currentSheetOnly)
        {
            ArgumentNullException.ThrowIfNull(canvas);
            List<SheetInfo> sheets = GetSheetsPendingStockUpdate(canvas, currentSheetOnly);
            if (sheets.Count == 0)
            {
                return;
            }

            string title = CommonFunction.GetUIMessage("UPDATE_SHEET_STOCK");
            MessageBoxResult answer = Common.ShowMessage(CommonFunction.GetUIMessage("DO_YOU_WANT_TO_UPDATE_SHEET_STOCK_QUANTITY_IN_DATABASE"), title, MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            bool deduct = answer == MessageBoxResult.Yes;
            if (deduct)
            {
                DeductSheetStock(canvas, sheets);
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

        internal static RemnantPreview? BuildRemnantPreview(CamCanvas camCanvas)
        {
            if (camCanvas.DataModel.ActiveDrawingObjects.Count == 0)
            {
                return null;
            }
            if (camCanvas.RemnantShapes == null)
            {
                return null;
            }
            List<UsedPortionTool> previousPortions = [.. from portion in camCanvas.DataModel.InformerDrawingObjects.OfType<UsedPortionTool>()
                                          select (UsedPortionTool)portion.Clone()];
            List<RemnantHelper.RemnantCandidate>? remnantCandidates = RemnantHelper.FindRemnantCandidates(camCanvas.CanvasRect, [.. camCanvas.GetCamShapes()], camCanvas.RemnantShapes, previousPortions);
            if (remnantCandidates != null && remnantCandidates.Count != 0)
            {
                List<IDrawObject> drawObjects = [.. camCanvas.GetCamShapes().SelectMany(camShape => camShape.GetDrawingObjects())];
                List<CloseShapeTool> reusableCloseShapes = [];
                List<StockUsedSheetInfo> latestStockUsedSheetInfos = [];
                for (int i = 0; i < remnantCandidates.Count; i++)
                {
                    RemnantHelper.RemnantCandidate candidate = remnantCandidates[i];
                    List<RemnantHelper.RemnantCandidate>? overlapping = FindOverlappingCandidates(candidate, remnantCandidates);
                    List<CloseShapeTool> closeShapes = candidate.InnerContours;
                    CloseShapeTool contour = candidate.Contour;
                    if (closeShapes == null || contour == null)
                    {
                        continue;
                    }
                    RectangleF boundingBox = contour.BoundingBox;
                    List<UsedPortionTool> usedPortions = [];
                    List<UsedPortionTool>? contourPortions = CreateRemnantPortions(closeShapes, drawObjects);
                    if (contourPortions != null)
                    {
                        usedPortions.AddRange(contourPortions);
                    }
                    StockUsedSheetInfo stockUsedSheetInfo = new()
                    {
                        MeasurementUnit = camCanvas.ConfigurationSettings.MeasurementUnit,
                        UsedPortionInfo = CreateUsedPortionInfo(usedPortions),
                        Height = boundingBox.Height.Round(2),
                        Width = boundingBox.Width.Round(2),
                        RemainingSheetBoundingBox = boundingBox
                    };
                    latestStockUsedSheetInfos.Add(stockUsedSheetInfo);
                    reusableCloseShapes.Add(contour);
                    if (overlapping != null && overlapping.Count > 0)
                    {
                        overlapping.ForEach(candidate =>
                        {
                            _ = remnantCandidates.Remove(candidate);
                        });
                    }
                    if (camCanvas.RemanantMarkingTexts.IsNullOrEmpty())
                    {
                        continue;
                    }
                    stockUsedSheetInfo.RemnantMarkingTexts = [];
                    foreach (TextMarkTool remanantMarkingText in camCanvas.RemanantMarkingTexts)
                    {
                        RemnantTextMarkInfo item = new()
                        {
                            TextInputParameter = remanantMarkingText.TextMarkToolParam.TextInputParameter ?? throw new UnreachableException("TextInputParameter has no point."),
                            Location = remanantMarkingText.TextMarkToolParam.Location
                        };
                        stockUsedSheetInfo.RemnantMarkingTexts.Add(item);
                    }
                }
                StockUsedSheetInfo? oldStockUsedSheetInfo = null;
                if (previousPortions != null && previousPortions.Count > 0)
                {
                    using SKPath remaining = ShapeClippingHelper.Rectangle(new Avalonia.Rect(0, -camCanvas.Height,
                        camCanvas.Width, camCanvas.Height));
                    foreach (UsedPortionTool usedPortion in previousPortions)
                    {
                        using SKPath cut = ShapeClippingHelper.CreatePath(CanvasContour.DescribeCadContours(usedPortion.CAMShapeParam.RequireClosedShapeOuterLayer()));
                        ShapeClippingHelper.Exclude(remaining, cut);
                    }
                    SKRect bounds = remaining.TightBounds;
                    RectangleF remainingBounds = new(bounds.Left, -bounds.Bottom, bounds.Width, bounds.Height);
                    UnitPoint shift = new UnitPoint(0.0, 0.0) - new UnitPoint(remainingBounds.Left.RoundToThreePrecision(), remainingBounds.Top.RoundToThreePrecision());
                    List<UsedPortionTool> clippedPortions = [.. previousPortions];
                    for (int i = 0; i < clippedPortions.Count; i++)
                    {
                        UsedPortionTool usedPortionTool = clippedPortions[i];
                        if (usedPortionTool.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects.FirstOrDefault() is not PolyLineTool polyLineTool)
                        {
                            continue;
                        }
                        List<UnitPoint> polylinePoints = polyLineTool.PolyLineParam.PolylinePoints;
                        int count = polylinePoints.Count;
                        for (int j = 0; j < polylinePoints.Count; j++)
                        {
                            UnitPoint point = polylinePoints[j];
                            point += shift;
                            if (point.Y < 0.0)
                            {
                                point.Y = 0.0;
                            }
                            polylinePoints[j] = point;
                            if (point.X.LessThanInP4(0.0))
                            {
                                polylinePoints.RemoveAt(j);
                                j--;
                            }
                            else
                            {
                                polylinePoints[j] = point;
                            }
                        }
                        if (count > polylinePoints.Count && polylinePoints.Count > 1)
                        {
                            UnitPoint first = polylinePoints.First();
                            UnitPoint last = polylinePoints.Last();
                            if (first.X > last.X)
                            {
                                polylinePoints.Reverse();
                                first = polylinePoints.First();
                                last = polylinePoints.Last();
                            }
                            if (!first.X.EqualsInPrecision4(0.0))
                            {
                                polylinePoints.Insert(0, new UnitPoint(0.0, first.YWhole));
                            }
                            if (!last.X.EqualsInPrecision4(0.0))
                            {
                                polylinePoints.Add(new UnitPoint(0.0, last.YWhole));
                            }
                            polylinePoints.Add(polylinePoints.First());
                        }
                        usedPortionTool.CAMShapeParam.ClosedShapeOuterLayer = CloseShapeTool.CreateCloseShapeFromDrawObject(polyLineTool);
                        double minArea = 1.0 * CommonConstants.MMScan;
                        if (usedPortionTool.CAMShapeParam.RequireClosedShapeOuterLayer().BoundingBox.Area() < minArea)
                        {
                            clippedPortions.RemoveAt(i);
                            i--;
                        }
                    }
                    StockUsedSheetInfo previous = new()
                    {
                        MeasurementUnit = camCanvas.ConfigurationSettings.MeasurementUnit,
                        UsedPortionInfo = CreateUsedPortionInfo(clippedPortions),
                        Height = Math.Round(bounds.Height, 2),
                        Width = Math.Round(bounds.Width, 2)
                    };
                    oldStockUsedSheetInfo = previous;
                }
                RemnantPreview dummyUsedSheetInfo = new()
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

        private static List<RemnantHelper.RemnantCandidate>? FindOverlappingCandidates(RemnantHelper.RemnantCandidate candidate, List<RemnantHelper.RemnantCandidate> remnantCandidates)
        {
            if (candidate != null && remnantCandidates != null && remnantCandidates.Count != 0 && remnantCandidates.Count != 1)
            {
                List<RemnantHelper.RemnantCandidate> list = [];
                foreach (RemnantHelper.RemnantCandidate item in remnantCandidates)
                {
                    if (item != candidate)
                    {
                        ContourRelation intersectionDetail = candidate.Contour.CompareContour(item.Contour, 0.0);
                        if (intersectionDetail == ContourRelation.Overlaps)
                        {
                            list.Add(item);
                        }
                    }
                }
                return list;
            }
            return null;
        }

        internal static List<UsedPortionTool>? CreateRemnantPortions(List<CloseShapeTool> closeShapes, List<IDrawObject>? drawObjects)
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
                List<IDrawObject>? otherDrawObjects = ExtractShapesInside(drawObjects, item);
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
