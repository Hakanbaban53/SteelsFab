using System;
using System.Collections.Generic;
using System.IO;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.VisualTree;
using SteelsCAM.CadCam.Command;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CommonResources;
using SteelsCAM.Data.Providers;
using SteelsCAM.DrawingGeometry;
using MessageBoxButtons = SteelsCAM.CadCam.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsCAM.CadCam.CommonEnums.MessageBoxIcon;
using MessageBoxResult = SteelsCAM.CadCam.CommonEnums.MessageBoxResult;

namespace SteelsCAM.CadCam.DrawingDialogs
{
    internal partial class StockSheetSelection : UserControl
    {
        private StockManager stockManager_0;

        private bool bool_0;
        private bool isExporting;

        private readonly global::SteelsCAM.CadCam.CAM.DrawingDialogs.StockSheetPreview preview = new();

        public StockSheetInfo SelectedStockSheetInfo { get; private set; }
        public bool Accepted { get; private set; }

        internal string Title => TextFor("SelectStockSheet");
        internal event Action? Finished;
        internal Func<StockSheetInfo, bool, Task<bool>>? EditSheet { get; set; }
        internal Func<string, string, MessageBoxButtons, MessageBoxIcon, Task<MessageBoxResult>>? ShowMessage { get; set; }
        internal Func<string, Func<string, Task<bool>>, Task<bool?>>? ExportStock { get; set; }

        public StockSheetSelection()
        {
            InitializeComponent();
            DialogHelper.ApplyLocalizedResources(this, "frmstocksheetselection");
            FlowDirection = CultureInfo.CurrentUICulture.TextInfo.IsRightToLeft ? FlowDirection.RightToLeft : FlowDirection.LeftToRight;
            foreach (DataGridColumn column in grdSheets.Columns)
            {
                column.Header = TextFor((string)column.Header);
            }

            method_12();

        }

        private void StockWindowSizeChanged(object sender, SizeChangedEventArgs e)
        {
            if (!e.HeightChanged)
            {
                return;
            }

            bool shortWindow = e.NewSize.Height < 420;
            StockBodyScroll.VerticalScrollBarVisibility = shortWindow ? ScrollBarVisibility.Auto : ScrollBarVisibility.Disabled;
            StockBody.Height = shortWindow ? 270 : double.NaN;
        }

        private string TextFor(string key)
        {
            return (string?)Resources[key];
        }

        private void ThemeChanged(object? sender, EventArgs args)
        {
            RefreshPreview();
        }

        private void SheetPreviewViewport_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            RefreshPreview();
        }

        private void RefreshPreview()
        {
            DrawingImage? image = null;
            Size viewport = SheetPreviewViewport.Bounds.Deflate(SheetViewer.Margin).Size;
            if (SelectedStockSheetInfo is { Width: > 0, Height: > 0 } sheet && viewport.Width > 0 && viewport.Height > 0)
            {
                try
                {
                    List<UsedPortionTool>? usedPortions = null;
                    if (sheet is StockUsedSheetInfo used && used.UsedPortionInfo != null)
                    {
                        preview.LoadRemnantText(used);
                        usedPortions = StockHelper.CreateUsedPortionTools(used);
                    }
                    image = preview.Render(usedPortions, sheet.Width, sheet.Height, viewport, rotated: false);
                }
                catch (Exception error)
                {
                    ExceptionHelper.LogError(error);
                }
            }
            SheetViewer.Source = image;
        }

        private static string method_1(Configuration configuration_0)
        {
            string text = "SteelsCAM-1";
            if (Directory.Exists(configuration_0.ExportDirectoryPath.Trim()))
            {
                int num = 0;
                bool flag;
                do
                {
                    num++;
                    flag = false;
                    text = (num >= 10) ? num.ToString(CultureInfo.CurrentCulture) : ("0" + num);
                    string value = text + "1";
                    string[] files = Directory.GetFiles(configuration_0.ExportDirectoryPath.Trim());
                    foreach (string path in files)
                    {
                        if (Path.GetFileNameWithoutExtension(path).Equals(text, StringComparison.Ordinal) || Path.GetFileNameWithoutExtension(path).Equals(value, StringComparison.Ordinal))
                        {
                            flag = true;
                            break;
                        }
                    }
                }
                while (flag);
            }
            return text;
        }

        private async void btnExportExcel_Click(object sender, RoutedEventArgs e)
        {
            if (isExporting)
            {
                return;
            }

            string[] keys = ["Code", "Machine", "Material", "Thickness", "Length", "Width", "Quantity", "TotalWeight",
                "UnitPrice", "TotalPrice", "Date", "UserNote", "Block"];
            Dictionary<string, string> headers = keys.ToDictionary(key => key, TextFor);
            Configuration configuration = Configuration.GetConfigurationCloned();
            try
            {
                isExporting = true;
                busyIndicator.IsVisible = true;
                StockWorkspace.IsEnabled = false;
                List<StockSheetInfo> entries = stockManager_0.StockSheetInfos;
                bool? saved = await ExportStock(method_1(configuration),
                    path => Task.Run(() => new ExcelStockSheetReportHelper().CreateSheetPlan(path, entries, headers))).ConfigureAwait(false);
                if (saved == null)
                {
                    return;
                }

                if (this.IsAttachedToVisualTree())
                {
                    _ = await ShowMessage(CommonFunction.GetUIMessage(saved.Value ? "FILES_SAVED" : "OPERATION_FAILED"),
                        TextFor("ExportExcel"), MessageBoxButtons.Ok, MessageBoxIcon.Information).ConfigureAwait(false);
                }
            }
            catch (Exception error)
            {
                ExceptionHelper.LogError(error);
                if (this.IsAttachedToVisualTree())
                {
                    _ = await ShowMessage(CommonFunction.GetUIMessage("OPERATION_FAILED"), TextFor("ExportExcel"),
                        MessageBoxButtons.Ok, MessageBoxIcon.Information).ConfigureAwait(false);
                }
            }
            finally
            {
                isExporting = false;
                busyIndicator.IsVisible = false;
                StockWorkspace.IsEnabled = true;
            }
        }

        private async void btnCreate_Click(object sender, RoutedEventArgs e)
        {
            StockSheetInfo sheet = new() { MeasurementUnit = Configuration.GetConfiguration().MeasurementUnit };
            if (await EditStockSheet(sheet, creating: true).ConfigureAwait(false))
            {
                stockManager_0.AddStockSheet(sheet);
                stockManager_0.Save();
                method_12();
            }
            _ = grdSheets.Focus();
        }

        private async void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedStockSheetInfo is { } selected)
            {
                StockSheetInfo sheet = (StockSheetInfo)selected.Clone();
                if (await EditStockSheet(sheet, creating: false).ConfigureAwait(false))
                {
                    int index = stockManager_0.StockSheetInfos.IndexOf(selected);
                    stockManager_0.StockSheetInfos[index] = sheet;
                    stockManager_0.Save();
                    method_12();
                }
                _ = grdSheets.Focus();
            }
        }

        private async Task<bool> EditStockSheet(StockSheetInfo sheet, bool creating)
        {
            if (!StockWorkspace.IsEnabled)
            {
                return false;
            }

            StockWorkspace.IsEnabled = false;
            try
            {
                return await EditSheet(sheet, creating).ConfigureAwait(false);
            }
            finally
            {
                StockWorkspace.IsEnabled = true;
            }
        }

        private void btnRemove_Click(object sender, RoutedEventArgs e)
        {
            if (grdSheets.SelectedItem != null)
            {
                StockSheetInfo? stockSheetInfo = grdSheets.SelectedItem as StockSheetInfo;
                _ = stockSheetInfo.Delete();
                _ = stockManager_0.StockSheetInfos.Remove(stockSheetInfo);
                stockManager_0.Save();
                method_12();
                if (stockManager_0.StockSheetInfos.Count > 0)
                {
                    grdSheets.SelectedIndex = 0;
                }
                _ = grdSheets.Focus();
            }
        }

        private async Task<bool> ValidateStockSelection()
        {
            Dictionary<int, string> machineMastersMachineNames = MachineMasterDataProvider.GetMachineMastersMachineNames();
            if (!method_3(machineMastersMachineNames, out bool bool_, out string string_))
            {
                string? uIMessage = CustomResourceManager.GetUIMessage("VALUE_NOT_FOUND_DATABASE");
                _ = await ShowMessage(string.Format(CultureInfo.CurrentCulture, uIMessage, SelectedStockSheetInfo.MachineName, SelectedStockSheetInfo.MachineId), CustomResourceManager.GetUIMessage("NOT_FOUND"), MessageBoxButtons.Ok, MessageBoxIcon.Warning).ConfigureAwait(false);
                return false;
            }

            Dictionary<int, string> materialMasterByMachineId = MaterialMasterDataProvider.Instance.GetMaterialMasterByMachineId(SelectedStockSheetInfo.MachineId);
            if (!method_4(materialMasterByMachineId, SelectedStockSheetInfo, out bool bool_2, out string string_2))
            {
                string? uIMessage2 = CustomResourceManager.GetUIMessage("VALUE_NOT_FOUND_DATABASE4");
                _ = await ShowMessage(string.Format(CultureInfo.CurrentCulture, uIMessage2, SelectedStockSheetInfo.MaterialName, SelectedStockSheetInfo.MachineName, SelectedStockSheetInfo.MachineId, SelectedStockSheetInfo.MaterialId), CustomResourceManager.GetUIMessage("NOT_FOUND"), MessageBoxButtons.Ok, MessageBoxIcon.Warning).ConfigureAwait(false);
                return false;
            }
            SelectedStockSheetInfo.method_0(materialMasterByMachineId);
            if (!bool_ || !bool_2)
            {
                string? uIMessage3 = CustomResourceManager.GetUIMessage("VALUE_NOT_FOUND_DATABASE1");
                string? uIMessage4 = CustomResourceManager.GetUIMessage("VALUE_NOT_FOUND_DATABASE2");
                string? uIMessage5 = CustomResourceManager.GetUIMessage("VALUE_NOT_FOUND_DATABASE3");
                string? uIMessage6 = CustomResourceManager.GetUIMessage("DATABASE");
                string? uIMessage7 = CustomResourceManager.GetUIMessage("SAVED_PLATE");
                object obj = TextFor("Machine");
                object obj2 = TextFor("Material");
                try
                {
                    string string_3 = string.Empty;
                    if (!bool_ && !bool_2)
                    {
                        string_3 = string.Format(CultureInfo.CurrentCulture, string.Concat(uIMessage3, "\n", uIMessage6, " : ", obj, " : {0}, ", obj2, " : {1}\n\n", uIMessage7, " : ", obj, " : {2}, ", obj2, " : {3}\n\n", uIMessage4, "\n", uIMessage5), string_, string_2, SelectedStockSheetInfo.MachineName, SelectedStockSheetInfo.MaterialName);
                    }
                    else if (!bool_)
                    {
                        string_3 = string.Format(CultureInfo.CurrentCulture, string.Concat(uIMessage3, "\n", uIMessage6, " : ", obj, " : {0} \n\n", uIMessage7, " : ", obj, " : {1} \n\n", uIMessage4, "\n", uIMessage5), string_, SelectedStockSheetInfo.MachineName);
                    }
                    else if (!bool_2)
                    {
                        string_3 = string.Format(CultureInfo.CurrentCulture, string.Concat(uIMessage3, "\n", uIMessage6, " : ", obj2, " : {0} \n\n", uIMessage7, " : ", obj2, " : {1} \n\n", uIMessage4, "\n", uIMessage5), string_2, SelectedStockSheetInfo.MaterialName);
                    }
                    MessageBoxResult dialogResult = await ShowMessage(string_3, CustomResourceManager.GetUIMessage("NOT_FOUND"), MessageBoxButtons.YesNo, MessageBoxIcon.Warning).ConfigureAwait(false);
                    if (dialogResult is MessageBoxResult.No or MessageBoxResult.Cancel)
                    {
                        return false;
                    }
                }
                catch (Exception exception_)
                {
                    ExceptionHelper.LogError(exception_);
                }
            }
            Dictionary<int, string> materialTypeNames = MaterialTypeDataProvider.Instance.GetMaterialTypeNames(SelectedStockSheetInfo.MaterialId, SelectedStockSheetInfo.MaterialThicknessId);
            if (!method_5(materialTypeNames))
            {
                string? uIMessage8 = CustomResourceManager.GetUIMessage("VALUE_NOT_FOUND_DATABASE5");
                _ = await ShowMessage(string.Format(CultureInfo.CurrentCulture, uIMessage8, SelectedStockSheetInfo.MaterialName, SelectedStockSheetInfo.MaterialThickness), CustomResourceManager.GetUIMessage("NOT_FOUND"), MessageBoxButtons.Ok, MessageBoxIcon.Warning).ConfigureAwait(false);
            }
            SelectedStockSheetInfo.method_2(materialTypeNames);
            return true;
        }

        private bool method_3(Dictionary<int, string> dictionary_0, out bool bool_2, out string string_0)
        {
            bool_2 = true;
            string_0 = string.Empty;
            if (dictionary_0.Count == 0)
            {
                return false;
            }
            if (dictionary_0.TryGetValue(SelectedStockSheetInfo.MachineId, out string_0))
            {
                if (!string.Equals(string_0, SelectedStockSheetInfo.MachineName, StringComparison.Ordinal))
                {
                    bool_2 = false;
                }
                return true;
            }
            return false;
        }

        private static bool method_4(Dictionary<int, string> dictionary_0, StockSheetInfo stockSheetInfo_0, out bool bool_2, out string string_0)
        {
            bool_2 = true;
            string_0 = string.Empty;
            if (dictionary_0.Count == 0)
            {
                return false;
            }
            if (dictionary_0.TryGetValue(stockSheetInfo_0.MaterialId, out string_0))
            {
                if (!string.Equals(string_0, stockSheetInfo_0.MaterialName, StringComparison.Ordinal))
                {
                    bool_2 = false;
                }
                return true;
            }
            return false;
        }

        private static bool method_5(Dictionary<int, string> dictionary_0)
        {
            return dictionary_0.Count != 0;
        }

        private async void btnOK_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedStockSheetInfo == null)
            {
                return;
            }
            if (SelectedStockSheetInfo.MeasurementUnit != Configuration.GetConfiguration().MeasurementUnit)
            {
                _ = await ShowMessage(CommonFunction.GetUIMessage("STOCK_SHEET_DOES_NOT_MATCH_MEASUREMENT_UNIT"), CommonFunction.GetUIMessage("ERROR"), MessageBoxButtons.Ok, MessageBoxIcon.Error).ConfigureAwait(false);
            }
            else if (!await ValidateStockSelection().ConfigureAwait(false))
            {
                _ = grdSheets.Focus();
            }
            else if (bool_0)
            {
                switch (await ShowMessage(CommonFunction.GetUIMessage("DO_YOU_WANT_TO_SAVE_SHEET_CHANGES"), Title, MessageBoxButtons.YesNoCancel, MessageBoxIcon.Warning).ConfigureAwait(false))
                {
                    case MessageBoxResult.Yes:
                        if (await SaveSheetChanges().ConfigureAwait(false))
                        {
                            Accept();
                        }
                        break;
                    case MessageBoxResult.No:
                        Accept();
                        break;
                    case MessageBoxResult.None:
                    case MessageBoxResult.Ok:
                    case MessageBoxResult.Cancel:
                    default:
                        break;
                }
            }
            else
            {
                Accept();
            }
        }

        private void Accept()
        {
            Accepted = true;
            Finished?.Invoke();
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            Finished?.Invoke();
        }

        private void grdSheets_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            StockSheetInfo? selected = grdSheets.SelectedItem as StockSheetInfo;
            if (!ReferenceEquals(SelectedStockSheetInfo, selected))
            {
                bool_0 = false;
                SelectedStockSheetInfo = selected;
                preview.Reset();
                RefreshPreview();
            }
            UpdateActions();
        }

        private void UpdateActions()
        {
            bool hasSelection = SelectedStockSheetInfo != null;
            btnEdit.IsEnabled = btnRemove.IsEnabled = hasSelection;
            btnMirrorH.IsEnabled = btnMirrorV.IsEnabled = btnRotateCW.IsEnabled = btnRotateCCW.IsEnabled = hasSelection;
            btnSave.IsEnabled = bool_0;
            btnOK.IsEnabled = SelectedStockSheetInfo is { IsBlocked: false, Quantity: > 0 };
            NoPreviewMessage.IsVisible = !hasSelection;
            EmptyStockMessage.IsVisible = stockManager_0.StockSheetInfos.Count == 0;
            btnExportExcel.IsEnabled = !EmptyStockMessage.IsVisible;
        }

        internal void FocusSelection()
        {
            _ = EmptyStockMessage.IsVisible ? btnCreate.Focus() : grdSheets.Focus();
        }

        protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
        {
            base.OnAttachedToVisualTree(e);
            AppTheme.Changed += ThemeChanged;
        }

        protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
        {
            AppTheme.Changed -= ThemeChanged;
            SheetViewer.Source = null;
            base.OnDetachedFromVisualTree(e);
        }

        private async void btnSave_Click(object sender, RoutedEventArgs e)
        {
            btnSave.IsEnabled = false;
            if (bool_0)
            {
                _ = await SaveSheetChanges().ConfigureAwait(false);
                bool_0 = false;
            }
        }

        private async Task<bool> SaveSheetChanges()
        {
            if (SelectedStockSheetInfo == null)
            {
                return false;
            }
            int index = stockManager_0.StockSheetInfos.IndexOf(SelectedStockSheetInfo);
            stockManager_0.StockSheetInfos[index] = SelectedStockSheetInfo;
            stockManager_0.Save();
            _ = await ShowMessage(CommonFunction.GetUIMessage("SHEET_INFO_SAVED"), Title, MessageBoxButtons.Ok, MessageBoxIcon.Information).ConfigureAwait(false);
            return true;
        }

        private void btnMirrorH_Click(object sender, RoutedEventArgs e)
        {
            if (method_11())
            {
                RectangleF rectangleF_ = new(0.0, 0.0, SelectedStockSheetInfo.Width, SelectedStockSheetInfo.Height);
                if (SelectedStockSheetInfo is StockUsedSheetInfo)
                {
                    StockUsedSheetInfo? stockUsedSheetInfo = SelectedStockSheetInfo as StockUsedSheetInfo;
                    StockUsedPortionInfo usedPortionInfo = stockUsedSheetInfo.UsedPortionInfo;
                    method_8(stockUsedSheetInfo.RemnantMarkingTexts, CommonEnums.eFlipType.YFlip, rectangleF_);
                    method_9(usedPortionInfo, CommonEnums.eFlipType.YFlip, rectangleF_);
                }
                RefreshPreview();
                bool_0 = true;
                btnSave.IsEnabled = true;
            }
        }

        private void btnMirrorV_Click(object sender, RoutedEventArgs e)
        {
            if (method_11())
            {
                RectangleF rectangleF_ = new(0.0, 0.0, SelectedStockSheetInfo.Width, SelectedStockSheetInfo.Height);
                if (SelectedStockSheetInfo is StockUsedSheetInfo)
                {
                    StockUsedSheetInfo? stockUsedSheetInfo = SelectedStockSheetInfo as StockUsedSheetInfo;
                    StockUsedPortionInfo usedPortionInfo = stockUsedSheetInfo.UsedPortionInfo;
                    method_9(usedPortionInfo, CommonEnums.eFlipType.XFlip, rectangleF_);
                    method_8(stockUsedSheetInfo.RemnantMarkingTexts, CommonEnums.eFlipType.XFlip, rectangleF_);
                }
                RefreshPreview();
                bool_0 = true;
                btnSave.IsEnabled = true;
            }
        }

        private void btnRotateCW_Click(object sender, RoutedEventArgs e)
        {
            if (!method_11())
            {
                return;
            }
            int num = -90;
            UnitPoint unitPoint_ = new(0.0, SelectedStockSheetInfo.Width);
            (SelectedStockSheetInfo.Height, SelectedStockSheetInfo.Width) = (SelectedStockSheetInfo.Width, SelectedStockSheetInfo.Height);
            if (SelectedStockSheetInfo is StockUsedSheetInfo)
            {
                StockUsedSheetInfo? stockUsedSheetInfo = SelectedStockSheetInfo as StockUsedSheetInfo;
                StockUsedPortionInfo usedPortionInfo = stockUsedSheetInfo.UsedPortionInfo;
                method_10(usedPortionInfo, num, unitPoint_);
                if (!stockUsedSheetInfo.RemnantMarkingTexts.IsNullOrEmpty())
                {
                    method_7(stockUsedSheetInfo.RemnantMarkingTexts, num, unitPoint_);
                }
            }
            RefreshPreview();
            bool_0 = true;
            btnSave.IsEnabled = true;
        }

        private void btnRotateCCW_Click(object sender, RoutedEventArgs e)
        {
            if (!method_11())
            {
                return;
            }
            int num = 90;
            UnitPoint unitPoint_ = new(SelectedStockSheetInfo.Height, 0.0);
            (SelectedStockSheetInfo.Height, SelectedStockSheetInfo.Width) = (SelectedStockSheetInfo.Width, SelectedStockSheetInfo.Height);
            if (SelectedStockSheetInfo is StockUsedSheetInfo)
            {
                StockUsedSheetInfo? stockUsedSheetInfo = SelectedStockSheetInfo as StockUsedSheetInfo;
                StockUsedPortionInfo usedPortionInfo = stockUsedSheetInfo.UsedPortionInfo;
                method_10(usedPortionInfo, num, unitPoint_);
                if (!stockUsedSheetInfo.RemnantMarkingTexts.IsNullOrEmpty())
                {
                    method_7(stockUsedSheetInfo.RemnantMarkingTexts, num, unitPoint_);
                }
            }
            RefreshPreview();
            bool_0 = true;
            btnSave.IsEnabled = true;
        }

        private void method_7(List<RemnantTextMarkInfo> list_0, double double_0, UnitPoint unitPoint_0)
        {
            if (list_0.IsNullOrEmpty())
            {
                return;
            }
            List<TextMarkTool>? list = preview.RemnantTextTools ?? global::SteelsCAM.CadCam.CAM.DrawingDialogs.StockSheetPreview.GetRemnantTextTools(list_0);
            if (list.IsNullOrEmpty())
            {
                return;
            }
            foreach (TextMarkTool item in list)
            {
                item.RotateShape(double_0, new UnitPoint(0.0, 0.0));
                if (!unitPoint_0.IsEmpty)
                {
                    item.Move(unitPoint_0);
                }
            }
            preview.RemnantTextTools = list;
        }

        private void method_8(List<RemnantTextMarkInfo> list_0, CommonEnums.eFlipType eFlipType_0, RectangleF rectangleF_0)
        {
            if (list_0.IsNullOrEmpty())
            {
                return;
            }
            double axisForFlip = MirrorHelper.GetAxisForFlip(eFlipType_0, rectangleF_0);
            List<TextMarkTool>? list = preview.RemnantTextTools ?? global::SteelsCAM.CadCam.CAM.DrawingDialogs.StockSheetPreview.GetRemnantTextTools(list_0);
            if (list.IsNullOrEmpty())
            {
                return;
            }
            foreach (TextMarkTool item in list)
            {
                if (eFlipType_0 == CommonEnums.eFlipType.YFlip)
                {
                    foreach (CloseShapeTool textMarkCloseShape in item.TextMarkToolParam.TextMarkCloseShapes)
                    {
                        textMarkCloseShape.UpdateMeasurementsAndLocation();
                    }
                    RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(item.TextMarkToolParam.TextMarkCloseShapes.Cast<IDrawObject>().ToList());
                    UnitPoint unitPoint = RectangleHelper.RectangleCenterPoint(boundingRectangle);
                    List<CloseShapeTool> list_1 = [];
                    item.TextMarkToolParam.TextMarkCloseShapes.ForEach(closeShapeTool_0 =>
                    {
                        list_1.Add((CloseShapeTool)closeShapeTool_0.Clone());
                    });
                    foreach (CloseShapeTool item2 in list_1)
                    {
                        MirrorHelper.MirrorCloseShape(axisForFlip, item2, eFlipType_0);
                        item2.UpdateMeasurementsAndLocation();
                    }
                    RectangleF boundingRectangle2 = RectangleHelper.GetBoundingRectangle(list_1.Cast<IDrawObject>().ToList());
                    UnitPoint unitPoint2 = RectangleHelper.RectangleCenterPoint(boundingRectangle2);
                    UnitPoint offSet = unitPoint2 - unitPoint;
                    foreach (CloseShapeTool textMarkCloseShape2 in item.TextMarkToolParam.TextMarkCloseShapes)
                    {
                        MirrorHelper.MirrorCloseShapeForHorizontal(textMarkCloseShape2, unitPoint);
                        textMarkCloseShape2.Move(offSet);
                        textMarkCloseShape2.UpdateMeasurementsAndLocation();
                    }
                    RectangleF boundingRectangle3 = RectangleHelper.GetBoundingRectangle(item.TextMarkToolParam.TextMarkCloseShapes.Cast<IDrawObject>().ToList());
                    _ = RectangleHelper.RectangleCenterPoint(boundingRectangle3);
                    continue;
                }
                foreach (CloseShapeTool textMarkCloseShape3 in item.TextMarkToolParam.TextMarkCloseShapes)
                {
                    MirrorHelper.MirrorCloseShape(axisForFlip, textMarkCloseShape3, eFlipType_0);
                    textMarkCloseShape3.UpdateMeasurementsAndLocation();
                }
            }
            preview.RemnantTextTools = list;
        }

        private static void method_9(StockUsedPortionInfo stockUsedPortionInfo_0, CommonEnums.eFlipType eFlipType_0, RectangleF rectangleF_0)
        {
            MirrorHelper.MirrorDrawingObjects(stockUsedPortionInfo_0.GetUsedSheetDrawObjs(), eFlipType_0, rectangleF_0);
            stockUsedPortionInfo_0.UsedSheetPoints = [.. stockUsedPortionInfo_0.UsedSheetPoints.Select(list_0 => MirrorHelper.MirrorPoints(list_0, eFlipType_0, rectangleF_0))];
        }

        private static void method_10(StockUsedPortionInfo stockUsedPortionInfo_0, double double_0, UnitPoint unitPoint_0)
        {
            List<List<UnitPoint>> usedSheetPoints = stockUsedPortionInfo_0.UsedSheetPoints;
            usedSheetPoints = [.. usedSheetPoints.Select(list_0 => list_0.Select(unitPoint_1 =>
            {
                UnitPoint rotatedPoint = PointHelper.GetRotatedPoint(unitPoint_1, new UnitPoint(0.0, 0.0), double_0);
                return unitPoint_0 + rotatedPoint;
            }).ToList())];
            stockUsedPortionInfo_0.UsedSheetPoints = usedSheetPoints;
            stockUsedPortionInfo_0.GetUsedSheetDrawObjs().ForEach(idrawObject_0 =>
            {
                idrawObject_0.RotateShape(double_0, new UnitPoint(0.0, 0.0));
                idrawObject_0.Move(unitPoint_0);
            });
        }

        private bool method_11()
        {
            return SelectedStockSheetInfo != null;
        }

        private void method_12()
        {
            StockManager.ReInit();
            stockManager_0 = StockManager.Current;
            grdSheets.ItemsSource = stockManager_0.StockSheetInfos;
            UpdateActions();
        }
    }
}
