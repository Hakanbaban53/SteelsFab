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
using System.Runtime.CompilerServices;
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
            [CompilerGenerated]
            private RectangleF rectangleF_0;

            public RectangleF SheetRectangle
            {
                [CompilerGenerated]
                get => rectangleF_0; [CompilerGenerated]
                set => rectangleF_0 = value;
            }

            [field: CompilerGenerated]
            public List<CloseShapeTool> ReusableCloseShapes
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            } = [];

            [field: CompilerGenerated]
            public List<StockUsedSheetInfo> LatestStockUsedSheetInfos
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            } = [];

            [field: CompilerGenerated]
            public StockUsedSheetInfo? OldStockUsedSheetInfo
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            [field: CompilerGenerated]
            public List<TextMarkTool>? RemnantMarkingTextInfos
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }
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

        public static StockUsedPortionInfo CreateUsedPortionInfo(IReadOnlyList<UsedPortionTool> list0)
        {
            return StockUsedPortionInfo.CreateNew([.. list0.SelectMany(usedPortionTool_0 => usedPortionTool_0.UsedIDrawObjs.Select(idrawObject_0 => idrawObject_0.Clone()))], [.. list0.Select(usedPortionTool_0 =>
            {
                List<UnitPoint> list = [.. usedPortionTool_0.CAMShapeParam.RequireClosedShapeOuterLayer().GetPolylinePoints(isAllPoints: true)];
                list.Reverse();
                return list;
            })]);
        }

        public static StockUsedPortionInfo CreateUsedPortionInfo(IReadOnlyList<List<UnitPoint>> list0, IReadOnlyList<IDrawObject> list1)
        {
            return StockUsedPortionInfo.CreateNew(list1, list0);
        }

        private static List<IDrawObject>? Smethod2(List<IDrawObject>? list_0, CloseShapeTool closeShapeTool_0)
        {
            if (list_0 != null && closeShapeTool_0 != null)
            {
                List<IDrawObject> list = [];
                {
                    foreach (IDrawObject item in list_0.ToList())
                    {
                        UnitPoint unitPoint_ = item.ShapeParam.Points[0];
                        if (closeShapeTool_0.IsPointInside(unitPoint_))
                        {
                            list.Add(item.Clone());
                            _ = list_0.Remove(item);
                        }
                    }
                    return list;
                }
            }
            return null;
        }

        private static bool Smethod3(CamCanvas wpfcamCanvas_0, SaveRemnantInput saveRemnantInput_0)
        {
            StockUsedPortionInfo usedPortionInfo = saveRemnantInput_0.UsedPortionInfo
                ?? throw new ArgumentException("Used portion information is required.", nameof(saveRemnantInput_0));
            RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(usedPortionInfo.UsedSheetDrawObjs.ToList());
            StockUsedSheetInfo stockUsedSheetInfo = new()
            {
                MeasurementUnit = wpfcamCanvas_0.ConfigurationSettings.MeasurementUnit
            };
            StockUsedSheetInfo stockUsedSheetInfo2 = stockUsedSheetInfo;
            Configuration configurationSettings = wpfcamCanvas_0.ConfigurationSettings;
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
            if (materialMasterByMachineId.TryGetValue(configurationSettings.MaterialId, out string? value1))
            {
                stockUsedSheetInfo2.MaterialName = value1;
            }
            stockUsedSheetInfo2.MaterialId = configurationSettings.MaterialId;
            MaterialThicknessDataProvider materialThicknessDataProvider = MaterialThicknessDataProvider.Instance;
            Dictionary<int, double> materialThicknessValue = materialThicknessDataProvider.GetMaterialThicknessValue(configurationSettings.MaterialThicknessId);
            if (materialThicknessValue.Count > 0)
            {
                stockUsedSheetInfo2.MaterialThickness = materialThicknessValue.Values.First();
            }
            stockUsedSheetInfo2.MaterialThicknessId = configurationSettings.MaterialThicknessId;
            stockUsedSheetInfo2.Code = saveRemnantInput_0.Code;
            stockUsedSheetInfo2.Date = DateTime.Now;
            stockUsedSheetInfo2.Quantity = wpfcamCanvas_0.CurrentSheetReplicateCount;
            stockUsedSheetInfo2.UserData = saveRemnantInput_0.UserData;
            stockUsedSheetInfo2.Height = saveRemnantInput_0.Height;
            stockUsedSheetInfo2.Width = saveRemnantInput_0.Width;
            StockUsedPortionInfo stockUsedPortionInfo = CreateUsedPortionInfo(usedPortionInfo.UsedSheetPoints, [.. usedPortionInfo.UsedSheetDrawObjs]);
            _ = StockUsedPortionInfo.Save();
            stockUsedSheetInfo2.UsedPortionInfo = stockUsedPortionInfo;
            stockUsedSheetInfo2.RemainingSheetWidth = Math.Round(boundingRectangle.Width, 2);
            stockUsedSheetInfo2.RemainingSheetHeight = Math.Round(boundingRectangle.Height, 2);
            stockUsedSheetInfo2.RemnantMarkingTexts = saveRemnantInput_0.RemnantMarkTextInfos;
            StockManager.Current.AddStockSheet(stockUsedSheetInfo2);
            return true;
        }

        private static bool Smethod4(CamCanvas wpfcamCanvas_0, SaveRemnantInput saveRemnantInput_0, StockSheetInfo stockSheetInfo_0)
        {
            StockUsedPortionInfo usedPortionInfo = saveRemnantInput_0.UsedPortionInfo
                ?? throw new ArgumentException("Used portion information is required.", nameof(saveRemnantInput_0));
            RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(usedPortionInfo.UsedSheetDrawObjs.ToList());
            StockUsedSheetInfo stockUsedSheetInfo = new()
            {
                MeasurementUnit = wpfcamCanvas_0.ConfigurationSettings.MeasurementUnit
            };
            StockUsedSheetInfo stockUsedSheetInfo2 = stockUsedSheetInfo;
            Dictionary<int, string> machineMastersMachineNames = MachineMasterDataProvider.GetMachineMastersMachineNames();
            if (machineMastersMachineNames.TryGetValue(stockSheetInfo_0.MachineId, out string? value))
            {
                stockUsedSheetInfo2.MachineName = value;
            }
            stockUsedSheetInfo2.MachineId = stockSheetInfo_0.MachineId;
            MaterialMasterDataProvider materialMasterDataProvider = MaterialMasterDataProvider.Instance;
            Dictionary<int, string> materialMasterByMachineId = materialMasterDataProvider.GetMaterialMasterByMachineId(stockSheetInfo_0.MachineId);
            if (materialMasterByMachineId.TryGetValue(stockSheetInfo_0.MaterialId, out string? value1))
            {
                stockUsedSheetInfo2.MaterialName = value1;
            }
            stockUsedSheetInfo2.MaterialId = stockSheetInfo_0.MaterialId;
            MaterialThicknessDataProvider materialThicknessDataProvider = MaterialThicknessDataProvider.Instance;
            Dictionary<int, double> materialThicknessValue = materialThicknessDataProvider.GetMaterialThicknessValue(stockSheetInfo_0.MaterialThicknessId);
            if (materialThicknessValue.Count > 0)
            {
                stockUsedSheetInfo2.MaterialThickness = materialThicknessValue.Values.First();
            }
            stockUsedSheetInfo2.MaterialThicknessId = stockSheetInfo_0.MaterialThicknessId;
            stockUsedSheetInfo2.Code = saveRemnantInput_0.Code;
            stockUsedSheetInfo2.Date = DateTime.Now;
            stockUsedSheetInfo2.Quantity = wpfcamCanvas_0.CurrentSheetReplicateCount;
            stockUsedSheetInfo2.UserData = saveRemnantInput_0.UserData;
            stockUsedSheetInfo2.Height = saveRemnantInput_0.Height;
            stockUsedSheetInfo2.Width = saveRemnantInput_0.Width;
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
                : current.StockSheetInfos.Max(stockSheetInfo_0 => stockSheetInfo_0.StockSheetInfoId) + 1;
        }

        public static StockSheetInfo? FindStockSheetInfo(int int0)
        {
            return int0 <= 0 ? null : StockManager.Current.FindStockSheetInfo(int0);
        }

        public static bool IsStockUsedSheetId(int int0)
        {
            return FindStockSheetInfo(int0) is StockUsedSheetInfo;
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

        internal static DummyUsedSheetInfo? Smethod7(CamCanvas wpfcamCanvas_0)
        {
            if (wpfcamCanvas_0.DataModel.ActiveDrawingObjects.Count == 0)
            {
                return null;
            }
            if (wpfcamCanvas_0.RemnantShapes == null)
            {
                return null;
            }
            List<UsedPortionTool> list = [.. from usedPortionTool_0 in wpfcamCanvas_0.DataModel.InformerDrawingObjects.OfType<UsedPortionTool>()
                                          select (UsedPortionTool)usedPortionTool_0.Clone()];
            List<RemnantHelper.RemnantCandidate>? list_0 = RemnantHelper.Smethod19(wpfcamCanvas_0.CanvasRect, [.. wpfcamCanvas_0.GetCamShapes()], wpfcamCanvas_0.RemnantShapes, list);
            if (list_0 != null && list_0.Count != 0)
            {
                List<IDrawObject> list_1 = [.. wpfcamCanvas_0.GetCamShapes().SelectMany(camshapeTool_0 => camshapeTool_0.GetDrawingObjects())];
                List<CloseShapeTool> list2 = [];
                List<StockUsedSheetInfo> list3 = [];
                for (int num = 0; num < list_0.Count; num++)
                {
                    RemnantHelper.RemnantCandidate @class = list_0[num];
                    List<RemnantHelper.RemnantCandidate>? list4 = Smethod8(@class, list_0);
                    List<CloseShapeTool> list_2 = @class.List_0;
                    CloseShapeTool closeShapeTool_ = @class.CloseShapeTool_0;
                    if (list_2 == null || closeShapeTool_ == null)
                    {
                        continue;
                    }
                    RectangleF boundingBox = closeShapeTool_.BoundingBox;
                    List<UsedPortionTool> list5 = [];
                    List<UsedPortionTool>? list6 = Smethod10(list_2, list_1);
                    if (list6 != null)
                    {
                        list5.AddRange(list6);
                    }
                    StockUsedSheetInfo stockUsedSheetInfo = new()
                    {
                        MeasurementUnit = wpfcamCanvas_0.ConfigurationSettings.MeasurementUnit,
                        UsedPortionInfo = CreateUsedPortionInfo(list5),
                        Height = boundingBox.Height.Round(2),
                        Width = boundingBox.Width.Round(2),
                        RemainingSheetBoundingBox = boundingBox
                    };
                    StockUsedSheetInfo stockUsedSheetInfo2 = stockUsedSheetInfo;
                    list3.Add(stockUsedSheetInfo2);
                    list2.Add(closeShapeTool_);
                    if (list4 != null && list4.Count > 0)
                    {
                        list4.ForEach(class2260_0 =>
                        {
                            _ = list_0.Remove(class2260_0);
                        });
                    }
                    if (wpfcamCanvas_0.RemanantMarkingTexts.IsNullOrEmpty())
                    {
                        continue;
                    }
                    stockUsedSheetInfo2.RemnantMarkingTexts = [];
                    foreach (TextMarkTool remanantMarkingText in wpfcamCanvas_0.RemanantMarkingTexts)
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
                    using SKPath remaining = ShapeClippingHelper.Rectangle(new Avalonia.Rect(0, -wpfcamCanvas_0.Height,
                        wpfcamCanvas_0.Width, wpfcamCanvas_0.Height));
                    foreach (UsedPortionTool item2 in list)
                    {
                        using SKPath cut = ShapeClippingHelper.CreatePath(CanvasContour.DescribeCadContours(item2.CAMShapeParam.RequireClosedShapeOuterLayer()));
                        ShapeClippingHelper.Exclude(remaining, cut);
                    }
                    SKRect bounds = remaining.TightBounds;
                    RectangleF rectangleF2 = new(bounds.Left, -bounds.Bottom, bounds.Width, bounds.Height);
                    UnitPoint unitPoint = new UnitPoint(0.0, 0.0) - new UnitPoint(rectangleF2.Left.RoundToThreePrecision(), rectangleF2.Top.RoundToThreePrecision());
                    List<UsedPortionTool> list7 = [.. list];
                    for (int num2 = 0; num2 < list7.Count; num2++)
                    {
                        UsedPortionTool usedPortionTool = list7[num2];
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
                            UnitPoint unitPoint2 = polylinePoints.First();
                            UnitPoint unitPoint3 = polylinePoints.Last();
                            if (unitPoint2.X > unitPoint3.X)
                            {
                                polylinePoints.Reverse();
                                unitPoint2 = polylinePoints.First();
                                unitPoint3 = polylinePoints.Last();
                            }
                            if (!unitPoint2.X.EqualsInPrecision4(0.0))
                            {
                                polylinePoints.Insert(0, new UnitPoint(0.0, unitPoint2.YWhole));
                            }
                            if (!unitPoint3.X.EqualsInPrecision4(0.0))
                            {
                                polylinePoints.Add(new UnitPoint(0.0, unitPoint3.YWhole));
                            }
                            polylinePoints.Add(polylinePoints.First());
                        }
                        usedPortionTool.CAMShapeParam.ClosedShapeOuterLayer = CloseShapeTool.CreateCloseShapeFromDrawObject(polyLineTool);
                        double num4 = 1.0 * CommonConstants.MMScan;
                        if (usedPortionTool.CAMShapeParam.RequireClosedShapeOuterLayer().BoundingBox.Area() < num4)
                        {
                            list7.RemoveAt(num2);
                            num2--;
                        }
                    }
                    StockUsedSheetInfo stockUsedSheetInfo3 = new()
                    {
                        MeasurementUnit = wpfcamCanvas_0.ConfigurationSettings.MeasurementUnit,
                        UsedPortionInfo = CreateUsedPortionInfo(list7),
                        Height = Math.Round(bounds.Height, 2),
                        Width = Math.Round(bounds.Width, 2)
                    };
                    oldStockUsedSheetInfo = stockUsedSheetInfo3;
                }
                if (!wpfcamCanvas_0.RemanantMarkingTexts.IsNullOrEmpty())
                {
                    _ = new RemnantTextMarkInfo();
                }
                DummyUsedSheetInfo dummyUsedSheetInfo = new()
                {
                    SheetRectangle = new RectangleF(0.0, 0.0, wpfcamCanvas_0.Width, wpfcamCanvas_0.Height),
                    ReusableCloseShapes = list2,
                    LatestStockUsedSheetInfos = list3,
                    OldStockUsedSheetInfo = oldStockUsedSheetInfo,
                    RemnantMarkingTextInfos = wpfcamCanvas_0.RemanantMarkingTexts
                };
                return dummyUsedSheetInfo;
            }
            return null;
        }

        private static List<RemnantHelper.RemnantCandidate>? Smethod8(RemnantHelper.RemnantCandidate class2260_0, List<RemnantHelper.RemnantCandidate> list_0)
        {
            if (class2260_0 != null && list_0 != null && list_0.Count != 0 && list_0.Count != 1)
            {
                List<RemnantHelper.RemnantCandidate> list = [];
                {
                    foreach (RemnantHelper.RemnantCandidate item in list_0)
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

        internal static List<UsedPortionTool>? Smethod10(List<CloseShapeTool> list_0, List<IDrawObject>? list_1)
        {
            List<UsedPortionTool> list = [];
            double num = 1.0 * CommonConstants.MMScan;
            for (int i = 0; i < list_0.Count; i++)
            {
                if (list_0[i].BoundingBox.Area() < num)
                {
                    list_0.RemoveAt(i);
                    i--;
                }
            }
            if (list_0.Count == 0)
            {
                return null;
            }
            foreach (CloseShapeTool item in list_0)
            {
                UsedPortionTool usedPortionTool = new();
                usedPortionTool.CAMShapeParam.ClosedShapeOuterLayer = item;
                List<IDrawObject>? list2 = Smethod2(list_1, item);
                if (list2 != null)
                {
                    usedPortionTool.UsedIDrawObjs.AddRange(list2);
                }
                usedPortionTool.UpdateShapeLocation();
                list.Add(usedPortionTool);
            }
            return list;
        }

    }
}
