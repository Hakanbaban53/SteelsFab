using SteelsFab.CadCam.CAM.Canvases;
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
using System.Runtime.CompilerServices;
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
            [field: CompilerGenerated]
            public required string String_0
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            [field: CompilerGenerated]
            public int NestedParts
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }
        }

        public static string GetFileName()
        {
            return Path.Combine(ApplicationPaths.MultiSheetDirectory, DateTime.Now.Ticks + ".CCM");
        }

        public static SheetInfo GetSheet(CamCanvas wpfcamCanvas0)
        {
            ArgumentNullException.ThrowIfNull(wpfcamCanvas0);
            SheetInfo sheetInfo = new()
            {
                OriginPoint = wpfcamCanvas0.OriginPoint,
                NestingGroupId = wpfcamCanvas0.NestingGroupId,
                ActiveLayer = wpfcamCanvas0.DataModel.ActiveLayer,
                InformerLayer = wpfcamCanvas0.DataModel.InformerLayer,
                InactiveLayer = wpfcamCanvas0.DataModel.InactiveLayer,
                DimensionLayer = wpfcamCanvas0.DataModel.DimensionLayer,
                PartsColletion = [.. wpfcamCanvas0.PartsCollection],
                RemnantTools = wpfcamCanvas0.RemnantShapes,
                ReplicationCount = wpfcamCanvas0.CurrentSheetReplicateCount,
                SheetSize = wpfcamCanvas0.GetMCanvasSizeInSizeF(),
                StockSheetId = wpfcamCanvas0.StockSheetId,
                IsStockSheetQtyUpdated = wpfcamCanvas0.IsStockSheetQtyUpdated,
                ToolPath = wpfcamCanvas0.ToolPath,
                FileName = wpfcamCanvas0.CurrentSheetName,
                SheetMargins = GetSheetMarginsFromCanvas(wpfcamCanvas0),
                DistanceBetweenShapes = GetPartSpacingFromCanvas(wpfcamCanvas0),
                UndoRedoBuffer = GetUndoRedoBufferFromCanvas(wpfcamCanvas0),
                RemnantTextMarkTools = wpfcamCanvas0.RemanantMarkingTexts
            };
            return sheetInfo;
        }

        internal static SheetInfo GetSheetForPreview(CamCanvas canvas, SteelsFab.CadCam.Shared.Graphics.Geometry.SizeF size)
        {
            SheetInfo sheet = GetSheet(canvas);
            sheet.SheetSize = new SizeF((float)size.Width, (float)size.Height);
            sheet.RemnantTool = canvas.RemnantShape;
            return sheet;
        }

        public static bool SaveSheet(CamCanvas wpfcamCanvas0, string? string0 = null)
        {
            if (string.IsNullOrEmpty(string0))
            {
                return SaveSheet(GetSheet(wpfcamCanvas0));
            }
            SheetInfo sheet = GetSheet(wpfcamCanvas0);
            sheet.FileName = string0;
            return SaveSheet(sheet);
        }

        public static bool SaveNestedSheet(CamCanvas wpfcamCanvas0, string? string0 = null)
        {
            if (string.IsNullOrEmpty(string0))
            {
                return SaveSheet(GetSheet(wpfcamCanvas0));
            }
            SheetInfo sheetInfo_ = GetSheet(wpfcamCanvas0);
            sheetInfo_.FileName = string0;
            List<IPartInfo> parts = sheetInfo_.PartsColletion ??= [];
            List<SheetNestingEntry> list = [];
            foreach (IPartInfo item2 in parts)
            {
                if (item2 is not GroupedPartInfo)
                {
                    SheetNestingEntry @class = new()
                    {
                        String_0 = item2.RequirePart().Id,
                        NestedParts = item2.NestedParts
                    };
                    SheetNestingEntry item = @class;
                    list.Add(item);
                }
            }
            Smethod0(ref sheetInfo_, wpfcamCanvas0);
            bool result = SaveSheet(sheetInfo_);
            foreach (IPartInfo part in parts)
            {
                if (part is not GroupedPartInfo)
                {
                    SheetNestingEntry? class2 = list.FirstOrDefault(class2574_0 => class2574_0.String_0.Equals(part.RequirePart().Id, StringComparison.Ordinal));
                    if (class2 != null)
                    {
                        part.NestedParts = class2.NestedParts;
                    }
                }
            }
            return result;
        }

        private static void Smethod0(ref SheetInfo sheetInfo_0, CamCanvas wpfcamCanvas_0)
        {
            List<IPartInfo> parts = sheetInfo_0.PartsColletion ??= [];
            List<CAMShapeTool> currentCamShapes = wpfcamCanvas_0.GetCurrentCamShapes();
            Dictionary<SinglePartInfo, int> singlePartInfosFromCamShapes = PartPanelHelper.GetSinglePartInfosFromCamShapes(currentCamShapes, wpfcamCanvas_0);
            if (singlePartInfosFromCamShapes is { Count: > 0 })
            {
                parts.Where(ipartInfo_0 => ipartInfo_0 is not GroupedPartInfo).ToList().ForEach(ipartInfo_0 =>
                {
                    ipartInfo_0.NestedParts = 0;
                });
                foreach (KeyValuePair<SinglePartInfo, int> item in singlePartInfosFromCamShapes)
                {
                    string id = item.Key.RequirePart().Id;
                    foreach (IPartInfo item2 in parts)
                    {
                        if (item2 is not GroupedPartInfo && item2.RequirePart().Id.Equals(id, StringComparison.Ordinal))
                        {
                            item2.NestedParts = item.Value;
                        }
                    }
                }
            }
        }

        public static void SetCanvasSize(CamCanvas wpfcamCanvas0, SheetInfo sheetInfo0)
        {
            ArgumentNullException.ThrowIfNull(sheetInfo0);
            SetCanvasSize(wpfcamCanvas0, sheetInfo0.SheetSize.Width, sheetInfo0.SheetSize.Height);
        }

        public static void SetCanvasSize(CamCanvas wpfcamCanvas0, double double0, double double1)
        {
            ArgumentNullException.ThrowIfNull(wpfcamCanvas0);
            wpfcamCanvas0.ConfigurationSettings.SheetWidth = double0;
            wpfcamCanvas0.ConfigurationSettings.SheetHeight = double1;
            wpfcamCanvas0.Width = double0;
            wpfcamCanvas0.Height = double1;
            wpfcamCanvas0.MCanvasSize = new SteelsFab.CadCam.Shared.Graphics.Geometry.SizeF(double0, double1);
        }

        public static bool SaveSheet(SheetInfo sheetInfo0)
        {
            ArgumentNullException.ThrowIfNull(sheetInfo0);
            if (string.IsNullOrEmpty(sheetInfo0.FileName))
            {
                sheetInfo0.FileName = GetFileName();
            }
            string fileName = sheetInfo0.FileName ?? GetFileName();
            try
            {
                AtomicUserFile.Replace(fileName, output => ProtobufDrawingFile.Write(output, sheetInfo0));
                return true;
            }
            catch (Exception error) when (ErrorPolicy.IsRecoverable(error))
            {
                ExceptionHelper.LogError(error);
                return false;
            }
        }

        public static bool LoadSheet(string? string0, [NotNullWhen(true)] out SheetInfo? sheetInfo0)
        {
            sheetInfo0 = null;
            if (!File.Exists(string0))
            {
                return false;
            }
            if (CamSheetDocument.IsSheetPath(string0) || string.Equals(Path.GetExtension(string0), ".cca", StringComparison.OrdinalIgnoreCase))
            {
                try
                {
                    using FileStream input = File.OpenRead(string0);
                    sheetInfo0 = NativeDrawingFile.ReadSheet(input, CancellationToken.None);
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
            SheetInfo? sheetInfo = SerializationHelper.ProtoDeserialize<SheetInfo>(string0);
            if (sheetInfo != null)
            {
                sheetInfo0 = sheetInfo;
                return true;
            }
            return false;
        }

        public static SheetInfo? LoadSheet(string string0)
        {
            _ = LoadSheet(string0, out SheetInfo? sheet);
            return sheet;
        }

        public static bool LoadSheetToCanvas(string string0, CamCanvas wpfcamCanvas0)
        {
            if (!LoadSheet(string0, out SheetInfo? sheetInfo_))
            {
                return false;
            }
            LoadCanvasFromSheetInfo(sheetInfo_, wpfcamCanvas0);
            return true;
        }

        public static void LoadCanvasFromSheetInfo(SheetInfo sheetInfo0, CamCanvas wpfcamCanvas0, bool bool0 = false)
        {
            ArgumentNullException.ThrowIfNull(sheetInfo0);
            sheetInfo0.ApplyStoredContourOffsets();
            ArgumentNullException.ThrowIfNull(wpfcamCanvas0);
            wpfcamCanvas0.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
            {
                wpfcamCanvas0.DataModel.DeleteAllObject();
                wpfcamCanvas0.UpdateOriginPoint(sheetInfo0.OriginPoint);
                wpfcamCanvas0.CurrentSheetReplicateCount = sheetInfo0.ReplicationCount;
                wpfcamCanvas0.SetSizeOfCanvas(new SteelsFab.CadCam.Shared.Graphics.Geometry.SizeF(sheetInfo0.SheetSize));
                if (bool0)
                {
                    wpfcamCanvas0.UpdateSheetName(wpfcamCanvas0.CurrentSheetName, sheetInfo0.FileName ?? wpfcamCanvas0.CurrentSheetName);
                }
                wpfcamCanvas0.LoadRemnantFromSheetInfo(sheetInfo0);
                wpfcamCanvas0.ToolPath = sheetInfo0.ToolPath;
                if (sheetInfo0.ActiveLayer is { } activeLayer)
                {
                    wpfcamCanvas0.DataModel.ActiveLayer.AddObject([.. activeLayer.Objects]);
                }
                if (sheetInfo0.InformerLayer is { } informerLayer)
                {
                    wpfcamCanvas0.DataModel.InformerLayer.AddObject([.. informerLayer.Objects]);
                }
                if (sheetInfo0.DimensionLayer is { } dimensionLayer)
                {
                    wpfcamCanvas0.DataModel.DimensionLayer.AddObject([.. dimensionLayer.Objects]);
                }
                wpfcamCanvas0.StockSheetId = sheetInfo0.StockSheetId;
                wpfcamCanvas0.IsStockSheetQtyUpdated = sheetInfo0.IsStockSheetQtyUpdated;
                LoadSheetMarginsToCanvas(wpfcamCanvas0, sheetInfo0);
                LoadPartSpacingToCanvas(wpfcamCanvas0, sheetInfo0);
                LoadUndoRedoBufferToCanvas(wpfcamCanvas0, sheetInfo0);
            });
        }

        public static void ExecuteOnSheets(CamCanvas wpfcamCanvas0, Action<CamCanvas, SheetInfo, int, bool> action1, Action<CamCanvas, SheetInfo, int> action2, bool bool0 = false)
        {
            ArgumentNullException.ThrowIfNull(wpfcamCanvas0);
            ArgumentNullException.ThrowIfNull(action1);
            ArgumentNullException.ThrowIfNull(action2);
            List<string> multiSheetFileNames = wpfcamCanvas0.MultiSheetFileNames;
            if (multiSheetFileNames.Count > 1)
            {
                wpfcamCanvas0.SaveShapesToMultiSheetDirectory();
                int num = -1;
                SheetInfo? sheetInfo_;
                for (int i = 0; i < multiSheetFileNames.Count; i++)
                {
                    string text = multiSheetFileNames[i];
                    if (wpfcamCanvas0.SelectedPanel is { } selectedPanel
                        && selectedPanel.Name.Equals(text, StringComparison.OrdinalIgnoreCase))
                    {
                        num = i;
                    }
                    else if (LoadSheet(text, out sheetInfo_))
                    {
                        wpfcamCanvas0.StockSheetId = sheetInfo_.StockSheetId;
                        SetCanvasSize(wpfcamCanvas0, sheetInfo_);
                        LoadUndoRedoBufferToCanvas(wpfcamCanvas0, sheetInfo_);
                        LoadSheetMarginsToCanvas(wpfcamCanvas0, sheetInfo_);
                        LoadPartSpacingToCanvas(wpfcamCanvas0, sheetInfo_);
                        action2(wpfcamCanvas0, sheetInfo_, i);
                        if (!bool0)
                        {
                            _ = SaveSheet(sheetInfo_);
                        }
                        wpfcamCanvas0.UpdateSheetPreview(i);
                    }
                }
                if (num != -1 && LoadSheet(multiSheetFileNames[num], out sheetInfo_))
                {
                    wpfcamCanvas0.StockSheetId = sheetInfo_.StockSheetId;
                    SetCanvasSize(wpfcamCanvas0, sheetInfo_);
                    LoadUndoRedoBufferToCanvas(wpfcamCanvas0, sheetInfo_);
                    LoadSheetMarginsToCanvas(wpfcamCanvas0, sheetInfo_);
                    LoadPartSpacingToCanvas(wpfcamCanvas0, sheetInfo_);
                    action1(wpfcamCanvas0, sheetInfo_, num, arg4: true);
                    if (!bool0)
                    {
                        _ = SaveSheet(sheetInfo_);
                    }
                    RefreshSheetRulers(wpfcamCanvas0);
                }
            }
            else
            {
                SheetInfo sheet = GetSheet(wpfcamCanvas0);
                wpfcamCanvas0.StockSheetId = sheet.StockSheetId;
                LoadUndoRedoBufferToCanvas(wpfcamCanvas0, sheet);
                LoadSheetMarginsToCanvas(wpfcamCanvas0, sheet);
                LoadPartSpacingToCanvas(wpfcamCanvas0, sheet);
                action1(wpfcamCanvas0, sheet, 0, arg4: false);
                if (!bool0)
                {
                    _ = SaveSheet(sheet);
                }
            }
        }

        public static void ExecuteOnSheetsInSquence(CamCanvas wpfcamCanvas0, Action<CamCanvas, SheetInfo, int, bool> action1, Action<CamCanvas, SheetInfo, int> action2, bool bool0 = false)
        {
            ArgumentNullException.ThrowIfNull(wpfcamCanvas0);
            ArgumentNullException.ThrowIfNull(action1);
            ArgumentNullException.ThrowIfNull(action2);
            List<string> multiSheetFileNames = wpfcamCanvas0.MultiSheetFileNames;
            if (multiSheetFileNames.Count > 1)
            {
                wpfcamCanvas0.ClearAll();
                int num = -1;
                SheetInfo? sheetInfo_;
                for (int i = 0; i < multiSheetFileNames.Count; i++)
                {
                    string text = multiSheetFileNames[i];
                    if (wpfcamCanvas0.SelectedPanel is { } selectedPanel
                        && selectedPanel.Name.Equals(text, StringComparison.OrdinalIgnoreCase))
                    {
                        num = i;
                    }
                    if (LoadSheet(text, out sheetInfo_))
                    {
                        wpfcamCanvas0.StockSheetId = sheetInfo_.StockSheetId;
                        SetCanvasSize(wpfcamCanvas0, sheetInfo_);
                        LoadUndoRedoBufferToCanvas(wpfcamCanvas0, sheetInfo_);
                        LoadSheetMarginsToCanvas(wpfcamCanvas0, sheetInfo_);
                        LoadPartSpacingToCanvas(wpfcamCanvas0, sheetInfo_);
                        action1(wpfcamCanvas0, sheetInfo_, i, arg4: true);
                        if (!bool0)
                        {
                            _ = SaveSheet(sheetInfo_);
                        }
                    }
                }
                if (num != -1 && LoadSheet(multiSheetFileNames[num], out sheetInfo_))
                {
                    wpfcamCanvas0.StockSheetId = sheetInfo_.StockSheetId;
                    SetCanvasSize(wpfcamCanvas0, sheetInfo_);
                    LoadUndoRedoBufferToCanvas(wpfcamCanvas0, sheetInfo_);
                    LoadSheetMarginsToCanvas(wpfcamCanvas0, sheetInfo_);
                    LoadPartSpacingToCanvas(wpfcamCanvas0, sheetInfo_);
                    action2(wpfcamCanvas0, sheetInfo_, num);
                    if (!bool0)
                    {
                        _ = SaveSheet(sheetInfo_);
                    }
                    RefreshSheetRulers(wpfcamCanvas0);
                }
            }
            else
            {
                SheetInfo sheet = GetSheet(wpfcamCanvas0);
                wpfcamCanvas0.StockSheetId = sheet.StockSheetId;
                SetCanvasSize(wpfcamCanvas0, sheet);
                LoadUndoRedoBufferToCanvas(wpfcamCanvas0, sheet);
                LoadSheetMarginsToCanvas(wpfcamCanvas0, sheet);
                LoadPartSpacingToCanvas(wpfcamCanvas0, sheet);
                action1(wpfcamCanvas0, sheet, 0, arg4: false);
                if (!bool0)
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

        public static void SaveEmptyObjectsToFile(string string0, SizeF? nullable0)
        {
            Configuration configuration = Configuration.GetConfiguration();
            FileManager.CheckDirectoryExistsOrCreate(ApplicationPaths.MultiSheetDirectory);
            SheetInfo sheetInfo = new()
            {
                FileName = string0,
                ActiveLayer = new DrawingLayer(CommonEnums.CanvasLayers.ActiveLayer, bool0: true),
                InformerLayer = new DrawingLayer(CommonEnums.CanvasLayers.InformerLayer, bool0: false),
                ToolPath = [],
                SheetSize = nullable0 ?? new SizeF((float)configuration.SheetWidth, (float)configuration.SheetHeight),
                ReplicationCount = 1
            };
            SheetInfo sheetInfo_ = sheetInfo;
            _ = SaveSheet(sheetInfo_);
        }

        public static void SaveEmptyObjectsToFile(string string0, CamCanvas wpfcamCanvas0)
        {
            ArgumentNullException.ThrowIfNull(wpfcamCanvas0);
            _ = wpfcamCanvas0.ConfigurationSettings;
            FileManager.CheckDirectoryExistsOrCreate(ApplicationPaths.MultiSheetDirectory);
            wpfcamCanvas0.CreateRemnantMarkingTexts();
            SheetInfo sheetInfo = new()
            {
                FileName = string0,
                ActiveLayer = wpfcamCanvas0.DataModel.ActiveLayer,
                InformerLayer = wpfcamCanvas0.DataModel.InformerLayer,
                ToolPath = wpfcamCanvas0.ToolPath,
                SheetSize = new SizeF((float)wpfcamCanvas0.Width, (float)wpfcamCanvas0.Height),
                ReplicationCount = wpfcamCanvas0.CurrentSheetReplicateCount,
                StockSheetId = wpfcamCanvas0.StockSheetId,
                IsStockSheetQtyUpdated = wpfcamCanvas0.IsStockSheetQtyUpdated,
                RemnantTextMarkTools = wpfcamCanvas0.RemanantMarkingTexts
            };
            SheetInfo sheetInfo_ = sheetInfo;
            _ = SaveSheet(sheetInfo_);
        }

        public static double CalculateWeight(double double0, double double1, double double2, double double3, CommonEnums.EMeasurementUnit eMeasurementUnit0)
        {
            return CalculateWeight(double0 * double1, double2, double3, eMeasurementUnit0);
        }

        public static double CalculateWeight(double double0, double double1, double double2, CommonEnums.EMeasurementUnit eMeasurementUnit0)
        {
            double num = double0 * double1 * double2;
            return eMeasurementUnit0 == CommonEnums.EMeasurementUnit.MM ? num / 1000.0 / 1000.0 : num;
        }

        public static void LoadSheetMarginsToCanvas(CamCanvas wpfcamCanvas0, SheetInfo sheetInfo0)
        {
            if (wpfcamCanvas0 != null && sheetInfo0 != null)
            {
                Configuration configurationSettings = wpfcamCanvas0.ConfigurationSettings;
                if (sheetInfo0.SheetMargins is not { } sheetMargins)
                {
                    sheetMargins = new SheetMargins
                    {
                        Left = configurationSettings.SheetLeftMargin,
                        Top = configurationSettings.SheetTopMargin,
                        Right = configurationSettings.SheetRightMargin,
                        Bottom = configurationSettings.SheetBottomMargin
                    };
                    sheetInfo0.SheetMargins = sheetMargins;
                    ManualNesting.SetSheetRectange(wpfcamCanvas0);
                }
                configurationSettings.SheetLeftMargin = sheetMargins.Left;
                configurationSettings.SheetTopMargin = sheetMargins.Top;
                configurationSettings.SheetRightMargin = sheetMargins.Right;
                configurationSettings.SheetBottomMargin = sheetMargins.Bottom;
                ManualNesting.SetSheetRectange(wpfcamCanvas0);
            }
        }

        public static SheetMargins? GetSheetMarginsFromCanvas(CamCanvas? wpfcamCanvas0)
        {
            if (wpfcamCanvas0 == null)
            {
                return null;
            }
            Configuration configurationSettings = wpfcamCanvas0.ConfigurationSettings;
            SheetMargins sheetMargins = new()
            {
                Left = configurationSettings.SheetLeftMargin,
                Top = configurationSettings.SheetTopMargin,
                Right = configurationSettings.SheetRightMargin,
                Bottom = configurationSettings.SheetBottomMargin
            };
            return sheetMargins;
        }

        public static void LoadPartSpacingToCanvas(CamCanvas wpfcamCanvas0, SheetInfo sheetInfo0)
        {
            if (wpfcamCanvas0 != null && sheetInfo0 != null)
            {
                Configuration configurationSettings = wpfcamCanvas0.ConfigurationSettings;
                if (sheetInfo0.DistanceBetweenShapes == -1.0)
                {
                    sheetInfo0.DistanceBetweenShapes = configurationSettings.DistanceBetweenShapes;
                }
                else
                {
                    configurationSettings.DistanceBetweenShapes = sheetInfo0.DistanceBetweenShapes;
                }
            }
        }

        public static double GetPartSpacingFromCanvas(CamCanvas wpfcamCanvas0)
        {
            return wpfcamCanvas0?.ConfigurationSettings.DistanceBetweenShapes ?? (-1.0);
        }

        public static void LoadUndoRedoBufferToCanvas(CamCanvas wpfcamCanvas0, SheetInfo sheetInfo0)
        {
            if (wpfcamCanvas0 != null && sheetInfo0 != null)
            {
                UndoRedoBuffer undoRedoBuffer = sheetInfo0.UndoRedoBuffer ??= new UndoRedoBuffer();
                wpfcamCanvas0.DataModel.SetUndoRedoBuffer(undoRedoBuffer);
                wpfcamCanvas0.MarkToolPathCurrent();
            }
        }

        public static UndoRedoBuffer GetUndoRedoBufferFromCanvas(CamCanvas wpfcamCanvas0)
        {
            return wpfcamCanvas0.DataModel.UndoRedoBuffer;
        }

        public static string TakeSheetBackup(CommonCanvas wpfcommonCanvas0, string string0)
        {
            string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(GetFileName());
            string empty;
            do
            {
                string fileNameWithoutExtension2 = Path.GetFileNameWithoutExtension(string0);
                string text = fileNameWithoutExtension;
                if (fileNameWithoutExtension2.Split('_').Length > 1)
                {
                    text = fileNameWithoutExtension + "_" + fileNameWithoutExtension2.Split('_').LastOrDefault();
                }
                ArgumentNullException.ThrowIfNull(wpfcommonCanvas0);
                text += wpfcommonCanvas0.GetUIMessage("CCM_FILE_EXT");
                empty = Path.Combine(ApplicationPaths.MultiSheetDirectory, text);
                if (File.Exists(empty))
                {
                    fileNameWithoutExtension = Path.GetFileNameWithoutExtension(GetFileName());
                }
            }
            while (File.Exists(empty));
            File.Copy(string0, empty);
            if (!LoadSheet(empty, out SheetInfo? sheetInfo_))
            {
                return empty;
            }
            sheetInfo_.FileName = empty;
            _ = SaveSheet(sheetInfo_);
            return empty;
        }

    }
}
