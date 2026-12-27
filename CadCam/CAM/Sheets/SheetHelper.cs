using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.Lead;
using SteelsFab.CadCam.CAM.Nesting;
using SteelsFab.CadCam.Shared.Canvases;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ImportExport;
using SteelsFab.CadCam.Shared.UndoRedo;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using System.Threading;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.Data;
using SteelsFab.Data.Storage;

namespace SteelsFab.CadCam.CAM.Sheets
{
    internal static class SheetHelper
    {
        private class SheetNestingEntry
        {
            public required string PartId { get; set; }

            public int NestedParts { get; set; }
        }

        public static string GetFileName()
        {
            return Path.Combine(ApplicationPaths.MultiSheetDirectory, DateTime.Now.Ticks + ".CCM");
        }

        // Loading a sheet takes its path as matching its parts, so an outdated one is not kept.
        private static ToolPath CurrentToolPathOf(CamCanvas camCanvas)
        {
            return camCanvas.IsToolPathCurrent ? camCanvas.ToolPath : [];
        }

        public static SheetInfo GetSheet(CamCanvas camCanvas)
        {
            ArgumentNullException.ThrowIfNull(camCanvas);
            SheetInfo sheetInfo = new()
            {
                OriginPoint = camCanvas.OriginPoint,
                NestingGroupId = camCanvas.NestingGroupId,
                ActiveLayer = camCanvas.DataModel.ActiveLayer,
                InformerLayer = camCanvas.DataModel.InformerLayer,
                InactiveLayer = camCanvas.DataModel.InactiveLayer,
                DimensionLayer = camCanvas.DataModel.DimensionLayer,
                PartsColletion = [.. camCanvas.PartsCollection],
                RemnantTools = camCanvas.RemnantShapes,
                ReplicationCount = camCanvas.CurrentSheetReplicateCount,
                SheetSize = camCanvas.GetMCanvasSizeInSizeF(),
                StockSheetId = camCanvas.StockSheetId,
                IsStockSheetQtyUpdated = camCanvas.IsStockSheetQtyUpdated,
                ToolPath = CurrentToolPathOf(camCanvas),
                FileName = camCanvas.CurrentSheetName,
                SheetMargins = GetSheetMarginsFromCanvas(camCanvas),
                DistanceBetweenShapes = GetPartSpacingFromCanvas(camCanvas),
                UndoRedoBuffer = GetUndoRedoBufferFromCanvas(camCanvas),
                RemnantTextMarkTools = camCanvas.RemanantMarkingTexts
            };
            return sheetInfo;
        }

        internal static SheetInfo GetSheetForPreview(CamCanvas canvas, Shared.Graphics.Geometry.SizeF size)
        {
            SheetInfo sheet = GetSheet(canvas);
            sheet.SheetSize = new SizeF((float)size.Width, (float)size.Height);
            sheet.RemnantTool = canvas.RemnantShape;
            return sheet;
        }

        public static bool SaveSheet(CamCanvas camCanvas, string? fileName = null)
        {
            if (string.IsNullOrEmpty(fileName))
            {
                return SaveSheet(GetSheet(camCanvas));
            }
            SheetInfo sheet = GetSheet(camCanvas);
            sheet.FileName = fileName;
            return SaveSheet(sheet);
        }

        public static bool SaveNestedSheet(CamCanvas camCanvas, string? fileName = null)
        {
            if (string.IsNullOrEmpty(fileName))
            {
                return SaveSheet(GetSheet(camCanvas));
            }
            SheetInfo sheet = GetSheet(camCanvas);
            sheet.FileName = fileName;
            List<IPartInfo> parts = sheet.PartsColletion ??= [];
            List<SheetNestingEntry> list = [];
            foreach (IPartInfo partInfo in parts)
            {
                if (partInfo is not GroupedPartInfo)
                {
                    SheetNestingEntry @class = new()
                    {
                        PartId = partInfo.RequirePart().Id,
                        NestedParts = partInfo.NestedParts
                    };
                    SheetNestingEntry item = @class;
                    list.Add(item);
                }
            }
            UpdateSheetParts(ref sheet, camCanvas);
            bool result = SaveSheet(sheet);
            foreach (IPartInfo part in parts)
            {
                if (part is not GroupedPartInfo)
                {
                    SheetNestingEntry? class2 = list.FirstOrDefault(sheetNestingEntry => sheetNestingEntry.PartId.Equals(part.RequirePart().Id, StringComparison.Ordinal));
                    if (class2 != null)
                    {
                        part.NestedParts = class2.NestedParts;
                    }
                }
            }
            return result;
        }

        private static void UpdateSheetParts(ref SheetInfo sheetInfo, CamCanvas camCanvas)
        {
            List<IPartInfo> parts = sheetInfo.PartsColletion ??= [];
            List<CAMShapeTool> currentCamShapes = camCanvas.GetCurrentCamShapes();
            Dictionary<SinglePartInfo, int> singlePartInfosFromCamShapes = PartPanelHelper.GetSinglePartInfosFromCamShapes(currentCamShapes, camCanvas);
            if (singlePartInfosFromCamShapes is { Count: > 0 })
            {
                parts.Where(otherPartInfo => otherPartInfo is not GroupedPartInfo).ToList().ForEach(secondPartInfo =>
                {
                    secondPartInfo.NestedParts = 0;
                });
                foreach (KeyValuePair<SinglePartInfo, int> item in singlePartInfosFromCamShapes)
                {
                    string id = item.Key.RequirePart().Id;
                    foreach (IPartInfo partInfo in parts)
                    {
                        if (partInfo is not GroupedPartInfo && partInfo.RequirePart().Id.Equals(id, StringComparison.Ordinal))
                        {
                            partInfo.NestedParts = item.Value;
                        }
                    }
                }
            }
        }

        public static void SetCanvasSize(CamCanvas camCanvas, SheetInfo sheetInfo)
        {
            ArgumentNullException.ThrowIfNull(sheetInfo);
            SetCanvasSize(camCanvas, sheetInfo.SheetSize.Width, sheetInfo.SheetSize.Height);
        }

        public static void SetCanvasSize(CamCanvas camCanvas, double width, double height)
        {
            ArgumentNullException.ThrowIfNull(camCanvas);
            camCanvas.ConfigurationSettings.SheetWidth = width;
            camCanvas.ConfigurationSettings.SheetHeight = height;
            camCanvas.Width = width;
            camCanvas.Height = height;
            camCanvas.MCanvasSize = new Shared.Graphics.Geometry.SizeF(width, height);
        }

        public static bool SaveSheet(SheetInfo sheetInfo)
        {
            ArgumentNullException.ThrowIfNull(sheetInfo);
            if (string.IsNullOrEmpty(sheetInfo.FileName))
            {
                sheetInfo.FileName = GetFileName();
            }
            string fileName = sheetInfo.FileName ?? GetFileName();
            try
            {
                AtomicUserFile.Replace(fileName, output => ProtobufDrawingFile.Write(output, sheetInfo));
                return true;
            }
            catch (Exception error) when (ErrorPolicy.IsRecoverable(error))
            {
                ExceptionHelper.LogError(error);
                return false;
            }
        }

        public static bool LoadSheet(string? path, [NotNullWhen(true)] out SheetInfo? otherSheetInfo)
        {
            otherSheetInfo = null;
            if (!File.Exists(path))
            {
                return false;
            }
            if (CamSheetDocument.IsSheetPath(path) || string.Equals(Path.GetExtension(path), ".cca", StringComparison.OrdinalIgnoreCase))
            {
                try
                {
                    using FileStream input = File.OpenRead(path);
                    otherSheetInfo = NativeDrawingFile.ReadSheet(input, CancellationToken.None);
                    return true;
                }
                catch (InvalidDataException)
                {
                    // Older sheets can use the application's original serialized representation.
                }
                catch (Exception error) when (error is IOException or UnauthorizedAccessException)
                {
                    ExceptionHelper.LogError(error);
                    return false;
                }
            }
            SheetInfo? sheetInfo = SerializationHelper.ProtoDeserialize<SheetInfo>(path);
            if (sheetInfo != null)
            {
                otherSheetInfo = sheetInfo;
                return true;
            }
            return false;
        }

        public static SheetInfo? LoadSheet(string path)
        {
            _ = LoadSheet(path, out SheetInfo? sheet);
            return sheet;
        }

        public static bool LoadSheetToCanvas(string currentSheetName, CamCanvas camCanvas)
        {
            if (!LoadSheet(currentSheetName, out SheetInfo? sheetInfo))
            {
                return false;
            }
            LoadCanvasFromSheetInfo(sheetInfo, camCanvas);
            return true;
        }

        public static void LoadCanvasFromSheetInfo(SheetInfo sheetInfo, CamCanvas camCanvas, bool keepView = false)
        {
            ArgumentNullException.ThrowIfNull(sheetInfo);
            sheetInfo.ApplyStoredContourOffsets();
            ArgumentNullException.ThrowIfNull(camCanvas);
            camCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
            {
                camCanvas.DataModel.DeleteAllObject();
                camCanvas.UpdateOriginPoint(sheetInfo.OriginPoint);
                camCanvas.CurrentSheetReplicateCount = sheetInfo.ReplicationCount;
                camCanvas.SetSizeOfCanvas(new Shared.Graphics.Geometry.SizeF(sheetInfo.SheetSize));
                if (keepView)
                {
                    camCanvas.UpdateSheetName(camCanvas.CurrentSheetName, sheetInfo.FileName ?? camCanvas.CurrentSheetName);
                }
                camCanvas.LoadRemnantFromSheetInfo(sheetInfo);
                camCanvas.ToolPath = sheetInfo.ToolPath;
                if (sheetInfo.ActiveLayer is { } activeLayer)
                {
                    camCanvas.DataModel.ActiveLayer.AddObject([.. activeLayer.Objects]);
                }
                if (sheetInfo.InformerLayer is { } informerLayer)
                {
                    camCanvas.DataModel.InformerLayer.AddObject([.. informerLayer.Objects]);
                }
                if (sheetInfo.DimensionLayer is { } dimensionLayer)
                {
                    camCanvas.DataModel.DimensionLayer.AddObject([.. dimensionLayer.Objects]);
                }
                camCanvas.StockSheetId = sheetInfo.StockSheetId;
                camCanvas.IsStockSheetQtyUpdated = sheetInfo.IsStockSheetQtyUpdated;
                LoadSheetMarginsToCanvas(camCanvas, sheetInfo);
                LoadPartSpacingToCanvas(camCanvas, sheetInfo);
                LoadUndoRedoBufferToCanvas(camCanvas, sheetInfo);
            });
        }

        public static void ExecuteOnSheets(CamCanvas camCanvas, Action<CamCanvas, SheetInfo, int, bool> action, Action<CamCanvas, SheetInfo, int> otherAction, bool isSequential = false)
        {
            ArgumentNullException.ThrowIfNull(camCanvas);
            ArgumentNullException.ThrowIfNull(action);
            ArgumentNullException.ThrowIfNull(otherAction);
            List<string> multiSheetFileNames = camCanvas.MultiSheetFileNames;
            if (multiSheetFileNames.Count > 1)
            {
                camCanvas.SaveShapesToMultiSheetDirectory();
                int num = -1;
                SheetInfo? sheetInfo;
                for (int i = 0; i < multiSheetFileNames.Count; i++)
                {
                    string text = multiSheetFileNames[i];
                    if (camCanvas.SelectedPanel is { } selectedPanel
                        && selectedPanel.Name.Equals(text, StringComparison.OrdinalIgnoreCase))
                    {
                        num = i;
                    }
                    else if (LoadSheet(text, out sheetInfo))
                    {
                        camCanvas.StockSheetId = sheetInfo.StockSheetId;
                        SetCanvasSize(camCanvas, sheetInfo);
                        LoadUndoRedoBufferToCanvas(camCanvas, sheetInfo);
                        LoadSheetMarginsToCanvas(camCanvas, sheetInfo);
                        LoadPartSpacingToCanvas(camCanvas, sheetInfo);
                        otherAction(camCanvas, sheetInfo, i);
                        if (!isSequential)
                        {
                            _ = SaveSheet(sheetInfo);
                        }
                        camCanvas.UpdateSheetPreview(i);
                    }
                }
                if (num != -1 && LoadSheet(multiSheetFileNames[num], out sheetInfo))
                {
                    camCanvas.StockSheetId = sheetInfo.StockSheetId;
                    SetCanvasSize(camCanvas, sheetInfo);
                    LoadUndoRedoBufferToCanvas(camCanvas, sheetInfo);
                    LoadSheetMarginsToCanvas(camCanvas, sheetInfo);
                    LoadPartSpacingToCanvas(camCanvas, sheetInfo);
                    action(camCanvas, sheetInfo, num, arg4: true);
                    if (!isSequential)
                    {
                        _ = SaveSheet(sheetInfo);
                    }
                    RefreshSheetRulers(camCanvas);
                }
            }
            else
            {
                SheetInfo sheet = GetSheet(camCanvas);
                camCanvas.StockSheetId = sheet.StockSheetId;
                LoadUndoRedoBufferToCanvas(camCanvas, sheet);
                LoadSheetMarginsToCanvas(camCanvas, sheet);
                LoadPartSpacingToCanvas(camCanvas, sheet);
                action(camCanvas, sheet, 0, arg4: false);
                if (!isSequential)
                {
                    _ = SaveSheet(sheet);
                }
            }
        }

        public static void ExecuteOnSheetsInSquence(CamCanvas camCanvas, Action<CamCanvas, SheetInfo, int, bool> action, Action<CamCanvas, SheetInfo, int> otherAction, bool isSequential = false)
        {
            ArgumentNullException.ThrowIfNull(camCanvas);
            ArgumentNullException.ThrowIfNull(action);
            ArgumentNullException.ThrowIfNull(otherAction);
            List<string> multiSheetFileNames = camCanvas.MultiSheetFileNames;
            if (multiSheetFileNames.Count > 1)
            {
                camCanvas.ClearAll();
                int num = -1;
                SheetInfo? sheetInfo;
                for (int i = 0; i < multiSheetFileNames.Count; i++)
                {
                    string text = multiSheetFileNames[i];
                    if (camCanvas.SelectedPanel is { } selectedPanel
                        && selectedPanel.Name.Equals(text, StringComparison.OrdinalIgnoreCase))
                    {
                        num = i;
                    }
                    if (LoadSheet(text, out sheetInfo))
                    {
                        camCanvas.StockSheetId = sheetInfo.StockSheetId;
                        SetCanvasSize(camCanvas, sheetInfo);
                        LoadUndoRedoBufferToCanvas(camCanvas, sheetInfo);
                        LoadSheetMarginsToCanvas(camCanvas, sheetInfo);
                        LoadPartSpacingToCanvas(camCanvas, sheetInfo);
                        action(camCanvas, sheetInfo, i, arg4: true);
                        if (!isSequential)
                        {
                            _ = SaveSheet(sheetInfo);
                        }
                    }
                }
                if (num != -1 && LoadSheet(multiSheetFileNames[num], out sheetInfo))
                {
                    camCanvas.StockSheetId = sheetInfo.StockSheetId;
                    SetCanvasSize(camCanvas, sheetInfo);
                    LoadUndoRedoBufferToCanvas(camCanvas, sheetInfo);
                    LoadSheetMarginsToCanvas(camCanvas, sheetInfo);
                    LoadPartSpacingToCanvas(camCanvas, sheetInfo);
                    otherAction(camCanvas, sheetInfo, num);
                    if (!isSequential)
                    {
                        _ = SaveSheet(sheetInfo);
                    }
                    RefreshSheetRulers(camCanvas);
                }
            }
            else
            {
                SheetInfo sheet = GetSheet(camCanvas);
                camCanvas.StockSheetId = sheet.StockSheetId;
                SetCanvasSize(camCanvas, sheet);
                LoadUndoRedoBufferToCanvas(camCanvas, sheet);
                LoadSheetMarginsToCanvas(camCanvas, sheet);
                LoadPartSpacingToCanvas(camCanvas, sheet);
                action(camCanvas, sheet, 0, arg4: false);
                if (!isSequential)
                {
                    _ = SaveSheet(sheet);
                }
            }
        }

        private static void RefreshSheetRulers(CamCanvas canvas)
        {
            Avalonia.Threading.Dispatcher.UIThread.EnsureUIThreadSync(() =>
            {
                if (canvas.DirectXCanvas is CamCanvasControl camSurface)
                {
                    camSurface.UpdateRuler();
                    camSurface.DoInvalidate();
                }
            });
        }

        public static void SaveEmptyObjectsToFile(string fileName, SizeF? nullable)
        {
            Configuration configuration = Configuration.GetConfiguration();
            FileManager.CheckDirectoryExistsOrCreate(ApplicationPaths.MultiSheetDirectory);
            SheetInfo sheetInfo = new()
            {
                FileName = fileName,
                ActiveLayer = new DrawingLayer(CommonEnums.CanvasLayers.ActiveLayer, isSelectable: true),
                InformerLayer = new DrawingLayer(CommonEnums.CanvasLayers.InformerLayer, isSelectable: false),
                ToolPath = [],
                SheetSize = nullable ?? new SizeF((float)configuration.SheetWidth, (float)configuration.SheetHeight),
                ReplicationCount = 1
            };
            SheetInfo otherSheetInfo = sheetInfo;
            _ = SaveSheet(otherSheetInfo);
        }

        public static void SaveEmptyObjectsToFile(string fileName, CamCanvas camCanvas)
        {
            ArgumentNullException.ThrowIfNull(camCanvas);
            _ = camCanvas.ConfigurationSettings;
            FileManager.CheckDirectoryExistsOrCreate(ApplicationPaths.MultiSheetDirectory);
            camCanvas.CreateRemnantMarkingTexts();
            SheetInfo sheetInfo = new()
            {
                FileName = fileName,
                ActiveLayer = camCanvas.DataModel.ActiveLayer,
                InformerLayer = camCanvas.DataModel.InformerLayer,
                ToolPath = CurrentToolPathOf(camCanvas),
                SheetSize = new SizeF((float)camCanvas.Width, (float)camCanvas.Height),
                ReplicationCount = camCanvas.CurrentSheetReplicateCount,
                StockSheetId = camCanvas.StockSheetId,
                IsStockSheetQtyUpdated = camCanvas.IsStockSheetQtyUpdated,
                RemnantTextMarkTools = camCanvas.RemanantMarkingTexts
            };
            SheetInfo otherSheetInfo = sheetInfo;
            _ = SaveSheet(otherSheetInfo);
        }

        public static double CalculateWeight(double camCanvasWidth, double height, double materialThickness, double materialDensity, CommonEnums.EMeasurementUnit measurementUnit)
        {
            return CalculateWeight(camCanvasWidth * height, materialThickness, materialDensity, measurementUnit);
        }

        public static double CalculateWeight(double area, double materialThickness, double materialDensity, CommonEnums.EMeasurementUnit measurementUnit)
        {
            double num = area * materialThickness * materialDensity;
            return measurementUnit == CommonEnums.EMeasurementUnit.MM ? num / 1000.0 / 1000.0 : num;
        }

        public static void LoadSheetMarginsToCanvas(CamCanvas camCanvas, SheetInfo sheetInfo)
        {
            if (camCanvas != null && sheetInfo != null)
            {
                Configuration configurationSettings = camCanvas.ConfigurationSettings;
                if (sheetInfo.SheetMargins is not { } sheetMargins)
                {
                    sheetMargins = new SheetMargins
                    {
                        Left = configurationSettings.SheetLeftMargin,
                        Top = configurationSettings.SheetTopMargin,
                        Right = configurationSettings.SheetRightMargin,
                        Bottom = configurationSettings.SheetBottomMargin
                    };
                    sheetInfo.SheetMargins = sheetMargins;
                    ManualNesting.SetSheetRectange(camCanvas);
                }
                configurationSettings.SheetLeftMargin = sheetMargins.Left;
                configurationSettings.SheetTopMargin = sheetMargins.Top;
                configurationSettings.SheetRightMargin = sheetMargins.Right;
                configurationSettings.SheetBottomMargin = sheetMargins.Bottom;
                ManualNesting.SetSheetRectange(camCanvas);
            }
        }

        public static SheetMargins? GetSheetMarginsFromCanvas(CamCanvas? camCanvas)
        {
            if (camCanvas == null)
            {
                return null;
            }
            Configuration configurationSettings = camCanvas.ConfigurationSettings;
            SheetMargins sheetMargins = new()
            {
                Left = configurationSettings.SheetLeftMargin,
                Top = configurationSettings.SheetTopMargin,
                Right = configurationSettings.SheetRightMargin,
                Bottom = configurationSettings.SheetBottomMargin
            };
            return sheetMargins;
        }

        public static void LoadPartSpacingToCanvas(CamCanvas camCanvas, SheetInfo sheetInfo)
        {
            if (camCanvas != null && sheetInfo != null)
            {
                Configuration configurationSettings = camCanvas.ConfigurationSettings;
                if (sheetInfo.DistanceBetweenShapes == -1.0)
                {
                    sheetInfo.DistanceBetweenShapes = configurationSettings.DistanceBetweenShapes;
                }
                else
                {
                    configurationSettings.DistanceBetweenShapes = sheetInfo.DistanceBetweenShapes;
                }
            }
        }

        public static double GetPartSpacingFromCanvas(CamCanvas camCanvas)
        {
            return camCanvas?.ConfigurationSettings.DistanceBetweenShapes ?? (-1.0);
        }

        public static void LoadUndoRedoBufferToCanvas(CamCanvas camCanvas, SheetInfo sheetInfo)
        {
            if (camCanvas != null && sheetInfo != null)
            {
                UndoRedoBuffer undoRedoBuffer = sheetInfo.UndoRedoBuffer ??= new UndoRedoBuffer();
                camCanvas.DataModel.SetUndoRedoBuffer(undoRedoBuffer);
                camCanvas.MarkToolPathCurrent();
            }
        }

        public static UndoRedoBuffer GetUndoRedoBufferFromCanvas(CamCanvas camCanvas)
        {
            return camCanvas.DataModel.UndoRedoBuffer;
        }

        public static string TakeSheetBackup(CommonCanvas commonCanvas, string sourcePath)
        {
            string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(GetFileName());
            string empty;
            do
            {
                string otherFileNameWithoutExtension = Path.GetFileNameWithoutExtension(sourcePath);
                string text = fileNameWithoutExtension;
                if (otherFileNameWithoutExtension.Split('_').Length > 1)
                {
                    text = fileNameWithoutExtension + "_" + otherFileNameWithoutExtension.Split('_').LastOrDefault();
                }
                ArgumentNullException.ThrowIfNull(commonCanvas);
                text += commonCanvas.GetUIMessage("CCM_FILE_EXT");
                empty = Path.Combine(ApplicationPaths.MultiSheetDirectory, text);
                if (File.Exists(empty))
                {
                    fileNameWithoutExtension = Path.GetFileNameWithoutExtension(GetFileName());
                }
            }
            while (File.Exists(empty));
            File.Copy(sourcePath, empty);
            if (!LoadSheet(empty, out SheetInfo? sheetInfo))
            {
                return empty;
            }
            sheetInfo.FileName = empty;
            _ = SaveSheet(sheetInfo);
            return empty;
        }

    }
}
