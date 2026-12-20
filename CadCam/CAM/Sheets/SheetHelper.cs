using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using SteelsCAM.CadCam.CAM.Lead;
using SteelsCAM.CadCam.CAM.Parts;
using SteelsCAM.CadCam.CAM.Sheets;
using SteelsCAM.CadCam.UndoRedo;
using SteelsCAM.CadCam.Canvases;
using SteelsCAM.CadCam.Rendering;
using SteelsCAM.Data;
using SteelsCAM.Data.Storage;

namespace SteelsCAM.CadCam
{
    public class SheetHelper
    {
        private class Class2574
        {
            [CompilerGenerated]
            private string string_0;

            [CompilerGenerated]
            private int int_0;

            public string String_0
            {
                [CompilerGenerated]
                get
                {
                    return string_0;
                }
                [CompilerGenerated]
                set
                {
                    string_0 = value;
                }
            }

            public int NestedParts
            {
                [CompilerGenerated]
                get
                {
                    return int_0;
                }
                [CompilerGenerated]
                set
                {
                    int_0 = value;
                }
            }
        }

        public static string GetFileName()
        {
            return Path.Combine(ApplicationPaths.MultiSheetDirectory, DateTime.Now.Ticks + ".CCM");
        }

        public static SheetInfo GetSheet(CamCanvas wpfcamCanvas_0)
        {
            SheetInfo sheetInfo = new();
            sheetInfo.OriginPoint = wpfcamCanvas_0.OriginPoint;
            sheetInfo.NestingGroupId = wpfcamCanvas_0.NestingGroupId;
            sheetInfo.ActiveLayer = wpfcamCanvas_0.DataModel.ActiveLayer;
            sheetInfo.InformerLayer = wpfcamCanvas_0.DataModel.InformerLayer;
            sheetInfo.InactiveLayer = wpfcamCanvas_0.DataModel.InactiveLayer;
            sheetInfo.DimensionLayer = wpfcamCanvas_0.DataModel.DimensionLayer;
            sheetInfo.PartsColletion = new List<IPartInfo>(wpfcamCanvas_0.PartsCollection);
            sheetInfo.RemnantTools = wpfcamCanvas_0.RemnantShapes;
            sheetInfo.ReplicationCount = wpfcamCanvas_0.CurrentSheetReplicateCount;
            sheetInfo.SheetSize = wpfcamCanvas_0.GetMCanvasSizeInSizeF();
            sheetInfo.StockSheetId = wpfcamCanvas_0.StockSheetId;
            sheetInfo.IsStockSheetQtyUpdated = wpfcamCanvas_0.IsStockSheetQtyUpdated;
            sheetInfo.ToolPath = wpfcamCanvas_0.ToolPath;
            sheetInfo.FileName = wpfcamCanvas_0.CurrentSheetName;
            sheetInfo.SheetMargins = GetSheetMarginsFromCanvas(wpfcamCanvas_0);
            sheetInfo.DistanceBetweenShapes = GetPartSpacingFromCanvas(wpfcamCanvas_0);
            sheetInfo.UndoRedoBuffer = GetUndoRedoBufferFromCanvas(wpfcamCanvas_0);
            sheetInfo.RemnantTextMarkTools = wpfcamCanvas_0.RemanantMarkingTexts;
            return sheetInfo;
        }

        internal static SheetInfo GetSheetForPreview(CamCanvas canvas, DrawingGeometry.SizeF size)
        {
            SheetInfo sheet = GetSheet(canvas);
            sheet.SheetSize = new SizeF((float)size.Width, (float)size.Height);
            sheet.RemnantTool = canvas.RemnantShape;
            return sheet;
        }

        public static bool SaveSheet(CamCanvas wpfcamCanvas_0, string string_0 = null)
        {
            if (string.IsNullOrEmpty(string_0))
            {
                return SaveSheet(GetSheet(wpfcamCanvas_0));
            }
            SheetInfo sheet = GetSheet(wpfcamCanvas_0);
            sheet.FileName = string_0;
            return SaveSheet(sheet);
        }

        public static bool SaveNestedSheet(CamCanvas wpfcamCanvas_0, string string_0 = null)
        {
            if (string.IsNullOrEmpty(string_0))
            {
                return SaveSheet(GetSheet(wpfcamCanvas_0));
            }
            SheetInfo sheetInfo_ = GetSheet(wpfcamCanvas_0);
            sheetInfo_.FileName = string_0;
            List<Class2574> list = new();
            foreach (IPartInfo item2 in sheetInfo_.PartsColletion)
            {
                if (!(item2 is GroupedPartInfo))
                {
                    Class2574 @class = new();
                    @class.String_0 = item2.Part.Id;
                    @class.NestedParts = item2.NestedParts;
                    Class2574 item = @class;
                    list.Add(item);
                }
            }
            smethod_0(ref sheetInfo_, wpfcamCanvas_0);
            bool result = SaveSheet(sheetInfo_);
            foreach (IPartInfo part in sheetInfo_.PartsColletion)
            {
                if (!(part is GroupedPartInfo))
                {
                    Class2574 class2 = list.Where((Class2574 class2574_0) => class2574_0.String_0.Equals(part.Part.Id)).FirstOrDefault();
                    if (class2 != null)
                    {
                        part.NestedParts = class2.NestedParts;
                    }
                }
            }
            return result;
        }

        private static void smethod_0(ref SheetInfo sheetInfo_0, CamCanvas wpfcamCanvas_0)
        {
            List<CAMShapeTool> currentCamShapes = wpfcamCanvas_0.GetCurrentCamShapes();
            Dictionary<SinglePartInfo, int> singlePartInfosFromCamShapes = PartPanelHelper.GetSinglePartInfosFromCamShapes(currentCamShapes, wpfcamCanvas_0);
            if (singlePartInfosFromCamShapes != null && singlePartInfosFromCamShapes.Count > 0)
            {
                sheetInfo_0.PartsColletion.Where((IPartInfo ipartInfo_0) => !(ipartInfo_0 is GroupedPartInfo)).ToList().ForEach((IPartInfo ipartInfo_0) =>
                {
                    ipartInfo_0.NestedParts = 0;
                });
            }
            foreach (KeyValuePair<SinglePartInfo, int> item in singlePartInfosFromCamShapes)
            {
                string id = item.Key.Part.Id;
                foreach (IPartInfo item2 in sheetInfo_0.PartsColletion)
                {
                    if (!(item2 is GroupedPartInfo) && item2.Part.Id.Equals(id))
                    {
                        item2.NestedParts = item.Value;
                    }
                }
            }
        }

        public static void SetCanvasSize(CamCanvas wpfcamCanvas_0, SheetInfo sheetInfo_0)
        {
            SetCanvasSize(wpfcamCanvas_0, sheetInfo_0.SheetSize.Width, sheetInfo_0.SheetSize.Height);
        }

        public static void SetCanvasSize(CamCanvas wpfcamCanvas_0, double double_0, double double_1)
        {
            wpfcamCanvas_0.ConfigurationSettings.SheetWidth = double_0;
            wpfcamCanvas_0.ConfigurationSettings.SheetHeight = double_1;
            wpfcamCanvas_0.Width = double_0;
            wpfcamCanvas_0.Height = double_1;
            wpfcamCanvas_0.MCanvasSize = new DrawingGeometry.SizeF(double_0, double_1);
        }

        public static bool SaveSheet(SheetInfo sheetInfo_0)
        {
            if (string.IsNullOrEmpty(sheetInfo_0.FileName))
            {
                sheetInfo_0.FileName = GetFileName();
            }
            try
            {
                AtomicUserFile.Replace(sheetInfo_0.FileName, output => ProtobufDrawingFile.Write(output, sheetInfo_0));
                return true;
            }
            catch (Exception error)
            {
                ExceptionHelper.LogError(error);
                return false;
            }
        }

        public static bool LoadSheet(string string_0, out SheetInfo sheetInfo_0)
        {
            sheetInfo_0 = null;
            if (!File.Exists(string_0))
            {
                return false;
            }
            if (CamSheetDocument.IsSheetPath(string_0) || string.Equals(Path.GetExtension(string_0), ".cca", StringComparison.OrdinalIgnoreCase))
            {
                try
                {
                    using FileStream input = File.OpenRead(string_0);
                    sheetInfo_0 = NativeDrawingFile.ReadSheet(input, CancellationToken.None);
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
            SheetInfo sheetInfo = SerializationHelper.ProtoDeserialize<SheetInfo>(string_0);
            if (sheetInfo != null)
            {
                sheetInfo_0 = sheetInfo;
                return true;
            }
            return false;
        }

        public static SheetInfo LoadSheet(string string_0)
        {
            LoadSheet(string_0, out SheetInfo sheet);
            return sheet;
        }

        public static bool LoadSheetToCanvas(string string_0, CamCanvas wpfcamCanvas_0)
        {
            if (!LoadSheet(string_0, out SheetInfo sheetInfo_))
            {
                return false;
            }
            LoadCanvasFromSheetInfo(sheetInfo_, wpfcamCanvas_0);
            return true;
        }

        public static void LoadCanvasFromSheetInfo(SheetInfo sheetInfo_0, CamCanvas wpfcamCanvas_0, bool bool_0 = false)
        {
            sheetInfo_0.ApplyStoredContourOffsets();
            wpfcamCanvas_0.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
            {
                wpfcamCanvas_0.DataModel.DeleteAllObject();
                wpfcamCanvas_0.UpdateOriginPoint(sheetInfo_0.OriginPoint);
                wpfcamCanvas_0.CurrentSheetReplicateCount = sheetInfo_0.ReplicationCount;
                wpfcamCanvas_0.SetSizeOfCanvas(new DrawingGeometry.SizeF(sheetInfo_0.SheetSize));
                if (bool_0)
                {
                    wpfcamCanvas_0.UpdateSheetName(wpfcamCanvas_0.CurrentSheetName, sheetInfo_0.FileName);
                }
                wpfcamCanvas_0.LoadRemnantFromSheetInfo(sheetInfo_0);
                wpfcamCanvas_0.ToolPath = sheetInfo_0.ToolPath;
                if (sheetInfo_0.ActiveLayer != null)
                {
                    wpfcamCanvas_0.DataModel.ActiveLayer.AddObject(sheetInfo_0.ActiveLayer.Objects.ToList());
                }
                if (sheetInfo_0.InformerLayer != null)
                {
                    wpfcamCanvas_0.DataModel.InformerLayer.AddObject(sheetInfo_0.InformerLayer.Objects.ToList());
                }
                if (sheetInfo_0.DimensionLayer != null)
                {
                    wpfcamCanvas_0.DataModel.DimensionLayer.AddObject(sheetInfo_0.DimensionLayer.Objects.ToList());
                }
                wpfcamCanvas_0.StockSheetId = sheetInfo_0.StockSheetId;
                wpfcamCanvas_0.IsStockSheetQtyUpdated = sheetInfo_0.IsStockSheetQtyUpdated;
                LoadSheetMarginsToCanvas(wpfcamCanvas_0, sheetInfo_0);
                LoadPartSpacingToCanvas(wpfcamCanvas_0, sheetInfo_0);
                LoadUndoRedoBufferToCanvas(wpfcamCanvas_0, sheetInfo_0);
            });
        }

        public static void ExecuteOnSheets(CamCanvas wpfcamCanvas_0, Action<CamCanvas, SheetInfo, int, bool> action_1, Action<CamCanvas, SheetInfo, int> action_2, bool bool_0 = false)
        {
            List<string> multiSheetFileNames = wpfcamCanvas_0.MultiSheetFileNames;
            if (multiSheetFileNames.Count > 1)
            {
                wpfcamCanvas_0.SaveShapesToMultiSheetDirectory();
                int num = -1;
                SheetInfo sheetInfo_;
                for (int i = 0; i < multiSheetFileNames.Count; i++)
                {
                    string text = multiSheetFileNames[i];
                    if (wpfcamCanvas_0.SelectedPanel.Name.Equals(text, StringComparison.InvariantCultureIgnoreCase))
                    {
                        num = i;
                    }
                    else if (LoadSheet(text, out sheetInfo_))
                    {
                        wpfcamCanvas_0.StockSheetId = sheetInfo_.StockSheetId;
                        SetCanvasSize(wpfcamCanvas_0, sheetInfo_);
                        LoadUndoRedoBufferToCanvas(wpfcamCanvas_0, sheetInfo_);
                        LoadSheetMarginsToCanvas(wpfcamCanvas_0, sheetInfo_);
                        LoadPartSpacingToCanvas(wpfcamCanvas_0, sheetInfo_);
                        action_2(wpfcamCanvas_0, sheetInfo_, i);
                        if (!bool_0)
                        {
                            SaveSheet(sheetInfo_);
                        }
                        wpfcamCanvas_0.UpdateSheetPreview(i);
                    }
                }
                if (num != -1 && LoadSheet(multiSheetFileNames[num], out sheetInfo_))
                {
                    wpfcamCanvas_0.StockSheetId = sheetInfo_.StockSheetId;
                    SetCanvasSize(wpfcamCanvas_0, sheetInfo_);
                    LoadUndoRedoBufferToCanvas(wpfcamCanvas_0, sheetInfo_);
                    LoadSheetMarginsToCanvas(wpfcamCanvas_0, sheetInfo_);
                    LoadPartSpacingToCanvas(wpfcamCanvas_0, sheetInfo_);
                    action_1(wpfcamCanvas_0, sheetInfo_, num, arg4: true);
                    if (!bool_0)
                    {
                        SaveSheet(sheetInfo_);
                    }
                    RefreshSheetRulers(wpfcamCanvas_0);
                }
            }
            else
            {
                SheetInfo sheet = GetSheet(wpfcamCanvas_0);
                wpfcamCanvas_0.StockSheetId = sheet.StockSheetId;
                LoadUndoRedoBufferToCanvas(wpfcamCanvas_0, sheet);
                LoadSheetMarginsToCanvas(wpfcamCanvas_0, sheet);
                LoadPartSpacingToCanvas(wpfcamCanvas_0, sheet);
                action_1(wpfcamCanvas_0, sheet, 0, arg4: false);
                if (!bool_0)
                {
                    SaveSheet(sheet);
                }
            }
        }

        public static void ExecuteOnSheetsInSquence(CamCanvas wpfcamCanvas_0, Action<CamCanvas, SheetInfo, int, bool> action_1, Action<CamCanvas, SheetInfo, int> action_2, bool bool_0 = false)
        {
            List<string> multiSheetFileNames = wpfcamCanvas_0.MultiSheetFileNames;
            if (multiSheetFileNames.Count > 1)
            {
                wpfcamCanvas_0.ClearAll();
                int num = -1;
                SheetInfo sheetInfo_;
                for (int i = 0; i < multiSheetFileNames.Count; i++)
                {
                    string text = multiSheetFileNames[i];
                    if (wpfcamCanvas_0.SelectedPanel.Name.Equals(text, StringComparison.InvariantCultureIgnoreCase))
                    {
                        num = i;
                    }
                    if (LoadSheet(text, out sheetInfo_))
                    {
                        wpfcamCanvas_0.StockSheetId = sheetInfo_.StockSheetId;
                        SetCanvasSize(wpfcamCanvas_0, sheetInfo_);
                        LoadUndoRedoBufferToCanvas(wpfcamCanvas_0, sheetInfo_);
                        LoadSheetMarginsToCanvas(wpfcamCanvas_0, sheetInfo_);
                        LoadPartSpacingToCanvas(wpfcamCanvas_0, sheetInfo_);
                        action_1(wpfcamCanvas_0, sheetInfo_, i, arg4: true);
                        if (!bool_0)
                        {
                            SaveSheet(sheetInfo_);
                        }
                    }
                }
                if (num != -1 && LoadSheet(multiSheetFileNames[num], out sheetInfo_))
                {
                    wpfcamCanvas_0.StockSheetId = sheetInfo_.StockSheetId;
                    SetCanvasSize(wpfcamCanvas_0, sheetInfo_);
                    LoadUndoRedoBufferToCanvas(wpfcamCanvas_0, sheetInfo_);
                    LoadSheetMarginsToCanvas(wpfcamCanvas_0, sheetInfo_);
                    LoadPartSpacingToCanvas(wpfcamCanvas_0, sheetInfo_);
                    action_2(wpfcamCanvas_0, sheetInfo_, num);
                    if (!bool_0)
                    {
                        SaveSheet(sheetInfo_);
                    }
                    RefreshSheetRulers(wpfcamCanvas_0);
                }
            }
            else
            {
                SheetInfo sheet = GetSheet(wpfcamCanvas_0);
                wpfcamCanvas_0.StockSheetId = sheet.StockSheetId;
                SetCanvasSize(wpfcamCanvas_0, sheet);
                LoadUndoRedoBufferToCanvas(wpfcamCanvas_0, sheet);
                LoadSheetMarginsToCanvas(wpfcamCanvas_0, sheet);
                LoadPartSpacingToCanvas(wpfcamCanvas_0, sheet);
                action_1(wpfcamCanvas_0, sheet, 0, arg4: false);
                if (!bool_0)
                {
                    SaveSheet(sheet);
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

        public static void SaveEmptyObjectsToFile(string string_0, SizeF? nullable_0)
        {
            Configuration configuration = Configuration.GetConfiguration();
            FileManager.CheckDirectoryExistsOrCreate(ApplicationPaths.MultiSheetDirectory);
            SheetInfo sheetInfo = new();
            sheetInfo.FileName = string_0;
            sheetInfo.ActiveLayer = new DrawingLayer(CommonEnums.CanvasLayers.ActiveLayer, bool_0: true);
            sheetInfo.InformerLayer = new DrawingLayer(CommonEnums.CanvasLayers.InformerLayer, bool_0: false);
            sheetInfo.ToolPath = new ToolPath();
            sheetInfo.SheetSize = nullable_0 ?? new SizeF((float)configuration.SheetWidth, (float)configuration.SheetHeight);
            sheetInfo.ReplicationCount = 1;
            SheetInfo sheetInfo_ = sheetInfo;
            SaveSheet(sheetInfo_);
        }

        public static void SaveEmptyObjectsToFile(string string_0, CamCanvas wpfcamCanvas_0)
        {
            _ = wpfcamCanvas_0.ConfigurationSettings;
            FileManager.CheckDirectoryExistsOrCreate(ApplicationPaths.MultiSheetDirectory);
            wpfcamCanvas_0.CreateRemnantMarkingTexts();
            SheetInfo sheetInfo = new();
            sheetInfo.FileName = string_0;
            sheetInfo.ActiveLayer = wpfcamCanvas_0.DataModel.ActiveLayer;
            sheetInfo.InformerLayer = wpfcamCanvas_0.DataModel.InformerLayer;
            sheetInfo.ToolPath = wpfcamCanvas_0.ToolPath;
            sheetInfo.SheetSize = new SizeF((float)wpfcamCanvas_0.Width, (float)wpfcamCanvas_0.Height);
            sheetInfo.ReplicationCount = wpfcamCanvas_0.CurrentSheetReplicateCount;
            sheetInfo.StockSheetId = wpfcamCanvas_0.StockSheetId;
            sheetInfo.IsStockSheetQtyUpdated = wpfcamCanvas_0.IsStockSheetQtyUpdated;
            sheetInfo.RemnantTextMarkTools = wpfcamCanvas_0.RemanantMarkingTexts;
            SheetInfo sheetInfo_ = sheetInfo;
            SaveSheet(sheetInfo_);
        }

        public static double CalculateWeight(double double_0, double double_1, double double_2, double double_3, CommonEnums.eMeasurementUnit eMeasurementUnit_0)
        {
            return CalculateWeight(double_0 * double_1, double_2, double_3, eMeasurementUnit_0);
        }

        public static double CalculateWeight(double double_0, double double_1, double double_2, CommonEnums.eMeasurementUnit eMeasurementUnit_0)
        {
            double num = double_0 * double_1 * double_2;
            if (eMeasurementUnit_0 == CommonEnums.eMeasurementUnit.MM)
            {
                return num / 1000.0 / 1000.0;
            }
            return num;
        }

        public static void LoadSheetMarginsToCanvas(CamCanvas wpfcamCanvas_0, SheetInfo sheetInfo_0)
        {
            if (wpfcamCanvas_0 != null && sheetInfo_0 != null)
            {
                Configuration configurationSettings = wpfcamCanvas_0.ConfigurationSettings;
                if (sheetInfo_0.SheetMargins == null)
                {
                    sheetInfo_0.SheetMargins = new SheetMargins
                    {
                        Left = configurationSettings.SheetLeftMargin,
                        Top = configurationSettings.SheetTopMargin,
                        Right = configurationSettings.SheetRightMargin,
                        Bottom = configurationSettings.SheetBottomMargin
                    };
                    ManualNesting.SetSheetRectange(wpfcamCanvas_0);
                }
                else
                {
                    configurationSettings.SheetLeftMargin = sheetInfo_0.SheetMargins.Left;
                    configurationSettings.SheetTopMargin = sheetInfo_0.SheetMargins.Top;
                    configurationSettings.SheetRightMargin = sheetInfo_0.SheetMargins.Right;
                    configurationSettings.SheetBottomMargin = sheetInfo_0.SheetMargins.Bottom;
                    ManualNesting.SetSheetRectange(wpfcamCanvas_0);
                }
            }
        }

        public static SheetMargins GetSheetMarginsFromCanvas(CamCanvas wpfcamCanvas_0)
        {
            if (wpfcamCanvas_0 == null)
            {
                return null;
            }
            Configuration configurationSettings = wpfcamCanvas_0.ConfigurationSettings;
            SheetMargins sheetMargins = new();
            sheetMargins.Left = configurationSettings.SheetLeftMargin;
            sheetMargins.Top = configurationSettings.SheetTopMargin;
            sheetMargins.Right = configurationSettings.SheetRightMargin;
            sheetMargins.Bottom = configurationSettings.SheetBottomMargin;
            return sheetMargins;
        }

        public static void LoadPartSpacingToCanvas(CamCanvas wpfcamCanvas_0, SheetInfo sheetInfo_0)
        {
            if (wpfcamCanvas_0 != null && sheetInfo_0 != null)
            {
                Configuration configurationSettings = wpfcamCanvas_0.ConfigurationSettings;
                if (sheetInfo_0.DistanceBetweenShapes == -1.0)
                {
                    sheetInfo_0.DistanceBetweenShapes = configurationSettings.DistanceBetweenShapes;
                }
                else
                {
                    configurationSettings.DistanceBetweenShapes = sheetInfo_0.DistanceBetweenShapes;
                }
            }
        }

        public static double GetPartSpacingFromCanvas(CamCanvas wpfcamCanvas_0)
        {
            return wpfcamCanvas_0?.ConfigurationSettings.DistanceBetweenShapes ?? (-1.0);
        }

        public static void LoadUndoRedoBufferToCanvas(CamCanvas wpfcamCanvas_0, SheetInfo sheetInfo_0)
        {
            if (wpfcamCanvas_0 != null && sheetInfo_0 != null)
            {
                if (sheetInfo_0.UndoRedoBuffer == null)
                {
                    sheetInfo_0.UndoRedoBuffer = new UndoRedoBuffer();
                }
                wpfcamCanvas_0.DataModel.SetUndoRedoBuffer(sheetInfo_0.UndoRedoBuffer);
                wpfcamCanvas_0.MarkToolPathCurrent();
            }
        }

        public static UndoRedoBuffer GetUndoRedoBufferFromCanvas(CamCanvas wpfcamCanvas_0)
        {
            return wpfcamCanvas_0?.DataModel.UndoRedoBuffer;
        }

        public static string TakeSheetBackup(CommonCanvas wpfcommonCanvas_0, string string_0)
        {
            string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(GetFileName());
            string empty;
            do
            {
                string fileNameWithoutExtension2 = Path.GetFileNameWithoutExtension(string_0);
                string text = fileNameWithoutExtension;
                if (fileNameWithoutExtension2.Split('_').Count() > 1)
                {
                    text = fileNameWithoutExtension + "_" + fileNameWithoutExtension2.Split('_').LastOrDefault();
                }
                text += wpfcommonCanvas_0.GetUIMessage("CCM_FILE_EXT");
                empty = Path.Combine(ApplicationPaths.MultiSheetDirectory, text);
                if (File.Exists(empty))
                {
                    fileNameWithoutExtension = Path.GetFileNameWithoutExtension(GetFileName());
                }
            }
            while (File.Exists(empty));
            File.Copy(string_0, empty);
            if (!LoadSheet(empty, out SheetInfo sheetInfo_))
            {
                return empty;
            }
            sheetInfo_.FileName = empty;
            SaveSheet(sheetInfo_);
            return empty;
        }

    }
}
