using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.CAM.Sheets;
using SteelsCAM.CadCam.CAMHelper;
using SteelsCAM.CadCam.Command;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.Canvases;
using SteelsCAM.Data.Providers;
using SteelsCAM.DrawingGeometry;
using MessageBoxButtons = SteelsCAM.CadCam.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsCAM.CadCam.CommonEnums.MessageBoxIcon;
using MessageBoxResult = SteelsCAM.CadCam.CommonEnums.MessageBoxResult;
using SteelsCAM.Data.Storage;
using SkiaSharp;

namespace SteelsCAM.CadCam
{
    public class StockHelper
    {
        public class DummyUsedSheetInfo
        {
            [CompilerGenerated]
            private RectangleF rectangleF_0;

            [CompilerGenerated]
            private List<CloseShapeTool> list_0;

            [CompilerGenerated]
            private List<StockUsedSheetInfo> list_1;

            [CompilerGenerated]
            private StockUsedSheetInfo stockUsedSheetInfo_0;

            [CompilerGenerated]
            private List<TextMarkTool> list_2;

            public RectangleF SheetRectangle
            {
                [CompilerGenerated]
                get
                {
                    return rectangleF_0;
                }
                [CompilerGenerated]
                set
                {
                    rectangleF_0 = value;
                }
            }

            public List<CloseShapeTool> ReusableCloseShapes
            {
                [CompilerGenerated]
                get
                {
                    return list_0;
                }
                [CompilerGenerated]
                set
                {
                    list_0 = value;
                }
            }

            public List<StockUsedSheetInfo> LatestStockUsedSheetInfos
            {
                [CompilerGenerated]
                get
                {
                    return list_1;
                }
                [CompilerGenerated]
                set
                {
                    list_1 = value;
                }
            }

            public StockUsedSheetInfo OldStockUsedSheetInfo
            {
                [CompilerGenerated]
                get
                {
                    return stockUsedSheetInfo_0;
                }
                [CompilerGenerated]
                set
                {
                    stockUsedSheetInfo_0 = value;
                }
            }

            public List<TextMarkTool> RemnantMarkingTextInfos
            {
                [CompilerGenerated]
                get
                {
                    return list_2;
                }
                [CompilerGenerated]
                set
                {
                    list_2 = value;
                }
            }
        }

        public static void SaveStockManager(StockManager stockManager_0)
        {
            SerializationHelper.XmlSerialize(stockManager_0, UserSettingsPaths.LegacySheetStock);
            if (!StockManager.IsStable)
            {
                StockManager.IsStable = true;
            }
        }

        public static StockManager GetStockManager()
        {
            if (!File.Exists(UserSettingsPaths.LegacySheetStock))
            {
                return null;
            }
            StockManager stockManager = SerializationHelper.XmlDeserialize<StockManager>(UserSettingsPaths.LegacySheetStock);
            if (stockManager == null)
            {
                return null;
            }
            stockManager.Validate();
            return stockManager;
        }

        public static List<UsedPortionTool> CreateUsedPortionTools(StockUsedSheetInfo stockUsedSheetInfo_0)
        {
            List<UsedPortionTool> usedPortionTools = stockUsedSheetInfo_0.UsedPortionInfo.GetUsedPortionTools();
            if (usedPortionTools != null && usedPortionTools.Count != 0)
            {
                return usedPortionTools;
            }
            return usedPortionTools;
        }

        public static StockUsedPortionInfo CreateUsedPortionInfo(List<UsedPortionTool> list_0)
        {
            return StockUsedPortionInfo.CreateNew(list_0.SelectMany((UsedPortionTool usedPortionTool_0) => usedPortionTool_0.UsedIDrawObjs.Select((IDrawObject idrawObject_0) => idrawObject_0.Clone())).ToList(), list_0.Select((UsedPortionTool usedPortionTool_0) =>
            {
                List<UnitPoint> list = usedPortionTool_0.CAMShapeParam.ClosedShapeOuterLayer.GetPolylinePoints(isAllPoints: true).ToList();
                list.Reverse();
                return list;
            }).ToList());
        }

        public static StockUsedPortionInfo CreateUsedPortionInfo(List<List<UnitPoint>> list_0, List<IDrawObject> list_1)
        {
            return StockUsedPortionInfo.CreateNew(list_1, list_0);
        }

        private static List<IDrawObject> smethod_2(List<IDrawObject> list_0, CloseShapeTool closeShapeTool_0)
        {
            if (list_0 != null && closeShapeTool_0 != null)
            {
                List<IDrawObject> list = new();
                {
                    foreach (IDrawObject item in list_0.ToList())
                    {
                        UnitPoint unitPoint_ = item.ShapeParam.Points[0];
                        if (closeShapeTool_0.IsPointInside(unitPoint_))
                        {
                            list.Add(item.Clone());
                            list_0.Remove(item);
                        }
                    }
                    return list;
                }
            }
            return null;
        }

        private static bool smethod_3(CamCanvas wpfcamCanvas_0, SaveRemnantInput saveRemnantInput_0)
        {
            StockUsedPortionInfo usedPortionInfo = saveRemnantInput_0.UsedPortionInfo;
            RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(usedPortionInfo.UsedSheetDrawObjs.ToList());
            StockUsedSheetInfo stockUsedSheetInfo = new();
            stockUsedSheetInfo.MeasurementUnit = wpfcamCanvas_0.ConfigurationSettings.MeasurementUnit;
            StockUsedSheetInfo stockUsedSheetInfo2 = stockUsedSheetInfo;
            Configuration configurationSettings = wpfcamCanvas_0.ConfigurationSettings;
            MachineMasterDataProvider machineMasterDataProvider = MachineMasterDataProvider.GetMachineMasterDataProvider();
            Dictionary<int, string> machineMastersMachineNames = machineMasterDataProvider.GetMachineMastersMachineNames();
            int machineId = configurationSettings.MachineId;
            if (machineId <= 0)
            {
                machineId = stockUsedSheetInfo2.MachineId;
            }
            if (machineMastersMachineNames.Keys.Contains(machineId))
            {
                stockUsedSheetInfo2.MachineName = machineMastersMachineNames[machineId];
            }
            stockUsedSheetInfo2.MachineId = machineId;
            MaterialMasterDataProvider materialMasterDataProvider = MaterialMasterDataProvider.GetMaterialMasterDataProvider();
            Dictionary<int, string> materialMasterByMachineId = materialMasterDataProvider.GetMaterialMasterByMachineId(machineId);
            if (materialMasterByMachineId.Keys.Contains(configurationSettings.MaterialId))
            {
                stockUsedSheetInfo2.MaterialName = materialMasterByMachineId[configurationSettings.MaterialId];
            }
            stockUsedSheetInfo2.MaterialId = configurationSettings.MaterialId;
            MaterialThicknessDataProvider materialThicknessDataProvider = MaterialThicknessDataProvider.GetMaterialThicknessDataProvider();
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
            StockUsedPortionInfo stockUsedPortionInfo = CreateUsedPortionInfo(usedPortionInfo.UsedSheetPoints, usedPortionInfo.UsedSheetDrawObjs.ToList());
            stockUsedPortionInfo.Save();
            stockUsedSheetInfo2.UsedPortionInfo = stockUsedPortionInfo;
            stockUsedSheetInfo2.RemainingSheetWidth = Math.Round(boundingRectangle.Width, 2);
            stockUsedSheetInfo2.RemainingSheetHeight = Math.Round(boundingRectangle.Height, 2);
            stockUsedSheetInfo2.RemnantMarkingTexts = saveRemnantInput_0.RemnantMarkTextInfos;
            StockManager.Current.AddStockSheet(stockUsedSheetInfo2);
            return true;
        }

        private static bool smethod_4(CamCanvas wpfcamCanvas_0, SaveRemnantInput saveRemnantInput_0, StockSheetInfo stockSheetInfo_0)
        {
            StockUsedPortionInfo usedPortionInfo = saveRemnantInput_0.UsedPortionInfo;
            RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(usedPortionInfo.UsedSheetDrawObjs.ToList());
            StockUsedSheetInfo stockUsedSheetInfo = new();
            stockUsedSheetInfo.MeasurementUnit = wpfcamCanvas_0.ConfigurationSettings.MeasurementUnit;
            StockUsedSheetInfo stockUsedSheetInfo2 = stockUsedSheetInfo;
            MachineMasterDataProvider machineMasterDataProvider = MachineMasterDataProvider.GetMachineMasterDataProvider();
            Dictionary<int, string> machineMastersMachineNames = machineMasterDataProvider.GetMachineMastersMachineNames();
            if (machineMastersMachineNames.Keys.Contains(stockSheetInfo_0.MachineId))
            {
                stockUsedSheetInfo2.MachineName = machineMastersMachineNames[stockSheetInfo_0.MachineId];
            }
            stockUsedSheetInfo2.MachineId = stockSheetInfo_0.MachineId;
            MaterialMasterDataProvider materialMasterDataProvider = MaterialMasterDataProvider.GetMaterialMasterDataProvider();
            Dictionary<int, string> materialMasterByMachineId = materialMasterDataProvider.GetMaterialMasterByMachineId(stockSheetInfo_0.MachineId);
            if (materialMasterByMachineId.Keys.Contains(stockSheetInfo_0.MaterialId))
            {
                stockUsedSheetInfo2.MaterialName = materialMasterByMachineId[stockSheetInfo_0.MaterialId];
            }
            stockUsedSheetInfo2.MaterialId = stockSheetInfo_0.MaterialId;
            MaterialThicknessDataProvider materialThicknessDataProvider = MaterialThicknessDataProvider.GetMaterialThicknessDataProvider();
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
            StockUsedPortionInfo stockUsedPortionInfo = CreateUsedPortionInfo(usedPortionInfo.UsedSheetPoints, usedPortionInfo.UsedSheetDrawObjs.ToList());
            stockUsedPortionInfo.Save();
            stockUsedSheetInfo2.UsedPortionInfo = stockUsedPortionInfo;
            stockUsedSheetInfo2.RemainingSheetWidth = Math.Round(boundingRectangle.Width, 2);
            stockUsedSheetInfo2.RemainingSheetHeight = Math.Round(boundingRectangle.Height, 2);
            StockManager.Current.AddStockSheet(stockUsedSheetInfo2);
            return true;
        }

        public static bool SaveStockUsedSheet(CamCanvas wpfcamCanvas_0, SaveRemnantInput saveRemnantInput_0)
        {
            if (!smethod_3(wpfcamCanvas_0, saveRemnantInput_0))
            {
                return false;
            }
            StockManager.Current.Save();
            return true;
        }

        public static bool SaveStockUsedSheet(CamCanvas wpfcamCanvas_0, SaveRemnantInput saveRemnantInput_0, StockSheetInfo stockSheetInfo_0)
        {
            if (!smethod_4(wpfcamCanvas_0, saveRemnantInput_0, stockSheetInfo_0))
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
            if (current.StockSheetInfos.Count == 0)
            {
                return 1;
            }
            return current.StockSheetInfos.Max((StockSheetInfo stockSheetInfo_0) => stockSheetInfo_0.StockSheetInfoId) + 1;
        }

        public static StockSheetInfo FindStockSheetInfo(int int_0)
        {
            if (int_0 <= 0)
            {
                return null;
            }
            return StockManager.Current.FindStockSheetInfo(int_0);
        }

        public static bool IsStockUsedSheetId(int int_0)
        {
            return FindStockSheetInfo(int_0) is StockUsedSheetInfo;
        }

        public static void UpdateSheetStock(CamCanvas wpfcamCanvas_0, bool bool_0)
        {
            List<SheetInfo> sheets = GetSheetsPendingStockUpdate(wpfcamCanvas_0, bool_0);
            if (sheets.Count == 0)
            {
                return;
            }

            string title = CommonFunction.GetUIMessage("UPDATE_SHEET_STOCK");
            MessageBoxResult answer = Common.ShowMessage(CommonFunction.GetUIMessage("DO_YOU_WANT_TO_UPDATE_SHEET_STOCK_QUANTITY_IN_DATABASE"), title, MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            bool deduct = answer == MessageBoxResult.Yes;
            if (deduct)
            {
                DeductSheetStock(wpfcamCanvas_0, sheets);
            }

            Common.ShowMessage(StockUpdateMessage(deduct), title, MessageBoxButtons.Ok, MessageBoxIcon.Information);
        }

        internal static List<SheetInfo> GetSheetsPendingStockUpdate(CamCanvas canvas, bool currentSheetOnly)
        {
            List<SheetInfo> sheets = new();
            if (currentSheetOnly)
            {
                if (SheetHelper.LoadSheet(canvas.CurrentSheetName, out SheetInfo sheet) && sheet.StockSheetId > -1 && !sheet.IsStockSheetQtyUpdated)
                {
                    sheets.Add(sheet);
                }

                return sheets;
            }

            foreach (string fileName in canvas.MultiSheetFileNames)
            {
                if (!SheetHelper.LoadSheet(fileName, out SheetInfo sheet))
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
                SheetHelper.SaveSheet(sheet);
            }
            canvas.IsStockSheetQtyUpdated = true;
        }

        internal static string StockUpdateMessage(bool deducted) => CommonFunction.GetUIMessage(deducted
            ? "SHEET_QUANTITY_IS_DEDUCTED_FROM_STOCK_MANAGEMENT"
            : "SHEET_QUANTITY_IS_NOT_DEDUCTED_FROM_STOCK_MANAGEMENT");

        internal static DummyUsedSheetInfo smethod_7(CamCanvas wpfcamCanvas_0)
        {
            if (wpfcamCanvas_0.DataModel.ActiveDrawingObjects.Count == 0)
            {
                return null;
            }
            if (wpfcamCanvas_0.RemnantShapes == null)
            {
                return null;
            }
            List<UsedPortionTool> list = (from usedPortionTool_0 in wpfcamCanvas_0.DataModel.InformerDrawingObjects.OfType<UsedPortionTool>()
                                          select usedPortionTool_0.Clone() as UsedPortionTool).ToList();
            List<RemnantHelper.Class2260> list_0 = RemnantHelper.smethod_19(wpfcamCanvas_0.CanvasRect, wpfcamCanvas_0.GetCamShapes().ToList(), wpfcamCanvas_0.RemnantShapes, list);
            if (list_0 != null && list_0.Count != 0)
            {
                List<IDrawObject> list_1 = wpfcamCanvas_0.GetCamShapes().SelectMany((CAMShapeTool camshapeTool_0) => camshapeTool_0.GetDrawingObjects()).ToList();
                List<CloseShapeTool> list2 = new();
                List<StockUsedSheetInfo> list3 = new();
                for (int num = 0; num < list_0.Count; num++)
                {
                    RemnantHelper.Class2260 @class = list_0[num];
                    List<RemnantHelper.Class2260> list4 = smethod_8(@class, list_0);
                    List<CloseShapeTool> list_2 = @class.List_0;
                    CloseShapeTool closeShapeTool_ = @class.CloseShapeTool_0;
                    if (list_2 == null || closeShapeTool_ == null)
                    {
                        continue;
                    }
                    RectangleF boundingBox = closeShapeTool_.BoundingBox;
                    List<UsedPortionTool> list5 = new();
                    List<UsedPortionTool> list6 = smethod_10(list_2, list_1);
                    if (list6 != null)
                    {
                        list5.AddRange(list6);
                    }
                    StockUsedSheetInfo stockUsedSheetInfo = new();
                    stockUsedSheetInfo.MeasurementUnit = wpfcamCanvas_0.ConfigurationSettings.MeasurementUnit;
                    stockUsedSheetInfo.UsedPortionInfo = CreateUsedPortionInfo(list5);
                    stockUsedSheetInfo.Height = boundingBox.Height.Round(2);
                    stockUsedSheetInfo.Width = boundingBox.Width.Round(2);
                    stockUsedSheetInfo.RemainingSheetBoundingBox = boundingBox;
                    StockUsedSheetInfo stockUsedSheetInfo2 = stockUsedSheetInfo;
                    list3.Add(stockUsedSheetInfo2);
                    list2.Add(closeShapeTool_);
                    if (list4 != null && list4.Count > 0)
                    {
                        list4.ForEach((RemnantHelper.Class2260 class2260_0) =>
                        {
                            list_0.Remove(class2260_0);
                        });
                    }
                    if (wpfcamCanvas_0.RemanantMarkingTexts.IsNullOrEmpty())
                    {
                        continue;
                    }
                    stockUsedSheetInfo2.RemnantMarkingTexts = new List<RemnantTextMarkInfo>();
                    foreach (TextMarkTool remanantMarkingText in wpfcamCanvas_0.RemanantMarkingTexts)
                    {
                        RemnantTextMarkInfo remnantTextMarkInfo = new();
                        remnantTextMarkInfo.TextInputParameter = remanantMarkingText.TextMarkToolParam.TextInputParameter;
                        remnantTextMarkInfo.Location = remanantMarkingText.TextMarkToolParam.Location;
                        RemnantTextMarkInfo item = remnantTextMarkInfo;
                        stockUsedSheetInfo2.RemnantMarkingTexts.Add(item);
                    }
                }
                StockUsedSheetInfo oldStockUsedSheetInfo = null;
                if (list != null && list.Count > 0)
                {
                    using SKPath remaining = ShapeClippingHelper.Rectangle(new Avalonia.Rect(0, -wpfcamCanvas_0.Height,
                        wpfcamCanvas_0.Width, wpfcamCanvas_0.Height));
                    foreach (UsedPortionTool item2 in list)
                    {
                        using SKPath cut = ShapeClippingHelper.CreatePath(CanvasContour.DescribeCadContours(item2.CAMShapeParam.ClosedShapeOuterLayer));
                        ShapeClippingHelper.Exclude(remaining, cut);
                    }
                    SKRect bounds = remaining.TightBounds;
                    RectangleF rectangleF2 = new(bounds.Left, -bounds.Bottom, bounds.Width, bounds.Height);
                    UnitPoint unitPoint = new UnitPoint(0.0, 0.0) - new UnitPoint(rectangleF2.Left.RoundToThreePrecision(), rectangleF2.Top.RoundToThreePrecision());
                    List<UsedPortionTool> list7 = list.ToList();
                    for (int num2 = 0; num2 < list7.Count; num2++)
                    {
                        UsedPortionTool usedPortionTool = list7[num2];
                        if (!(usedPortionTool.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects.FirstOrDefault() is PolyLineTool polyLineTool))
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
                        if (usedPortionTool.CAMShapeParam.ClosedShapeOuterLayer.BoundingBox.Area() < num4)
                        {
                            list7.RemoveAt(num2);
                            num2--;
                        }
                    }
                    StockUsedSheetInfo stockUsedSheetInfo3 = new();
                    stockUsedSheetInfo3.MeasurementUnit = wpfcamCanvas_0.ConfigurationSettings.MeasurementUnit;
                    stockUsedSheetInfo3.UsedPortionInfo = CreateUsedPortionInfo(list7);
                    stockUsedSheetInfo3.Height = Math.Round(bounds.Height, 2);
                    stockUsedSheetInfo3.Width = Math.Round(bounds.Width, 2);
                    oldStockUsedSheetInfo = stockUsedSheetInfo3;
                }
                if (!wpfcamCanvas_0.RemanantMarkingTexts.IsNullOrEmpty())
                {
                    new RemnantTextMarkInfo();
                }
                DummyUsedSheetInfo dummyUsedSheetInfo = new();
                dummyUsedSheetInfo.SheetRectangle = new RectangleF(0.0, 0.0, wpfcamCanvas_0.Width, wpfcamCanvas_0.Height);
                dummyUsedSheetInfo.ReusableCloseShapes = list2;
                dummyUsedSheetInfo.LatestStockUsedSheetInfos = list3;
                dummyUsedSheetInfo.OldStockUsedSheetInfo = oldStockUsedSheetInfo;
                dummyUsedSheetInfo.RemnantMarkingTextInfos = wpfcamCanvas_0.RemanantMarkingTexts;
                return dummyUsedSheetInfo;
            }
            return null;
        }

        private static List<RemnantHelper.Class2260> smethod_8(RemnantHelper.Class2260 class2260_0, List<RemnantHelper.Class2260> list_0)
        {
            if (class2260_0 != null && list_0 != null && list_0.Count != 0 && list_0.Count != 1)
            {
                List<RemnantHelper.Class2260> list = new();
                {
                    foreach (RemnantHelper.Class2260 item in list_0)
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

        internal static List<UsedPortionTool> smethod_10(List<CloseShapeTool> list_0, List<IDrawObject> list_1)
        {
            List<UsedPortionTool> list = new();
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
                List<IDrawObject> list2 = smethod_2(list_1, item);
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
