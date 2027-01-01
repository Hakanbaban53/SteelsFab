using SteelsFab.CadCam.CAM.Remnants;
using SteelsFab.CadCam.CAM.Sheets;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using SteelsFab.Data;
using System;
using System.Diagnostics.CodeAnalysis;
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
using SteelsFab.CadCam.CAM.Reports;
using SteelsFab.Data.Providers;
using MessageBoxButtons = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxIcon;
using MessageBoxResult = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxResult;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.CAM.DrawingDialogs
{
    internal partial class StockSheetSelection : UserControl
    {
        private StockManager stockManager;

        private bool isEnabled;
        private bool isExporting;

        private readonly StockSheetPreview preview = new();

        public StockSheetInfo? SelectedStockSheetInfo { get; private set; }
        public bool Accepted { get; private set; }

        internal string Title => TextFor("SelectStockSheet");
        internal event Action? Finished;
        internal Func<StockSheetInfo, bool, Task<bool>>? EditSheet { get; set; }
        internal Func<string, string, MessageBoxButtons, MessageBoxIcon, Task<MessageBoxResult>>? ShowMessage { get; set; }
        internal Func<string, Func<string, Task<bool>>, Task<bool?>>? ExportStock { get; set; }

        // The grid finds these properties by name to edit and sort. Native AOT removes them unless they are listed here.
        [DynamicDependency(DynamicallyAccessedMemberTypes.PublicProperties, typeof(StockSheetInfo))]
        public StockSheetSelection()
        {
            StockManager.ReInit();
            stockManager = StockManager.Current;
            InitializeComponent();
            DialogHelper.ApplyLocalizedResources(this, "frmstocksheetselection");
            FlowDirection = CultureInfo.CurrentUICulture.TextInfo.IsRightToLeft ? FlowDirection.RightToLeft : FlowDirection.LeftToRight;
            foreach (DataGridColumn column in grdSheets.Columns)
            {
                column.Header = TextFor((string)column.Header);
            }

            grdSheets.ItemsSource = stockManager.StockSheetInfos;
            UpdateActions();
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
            return DialogHelper.FindLocalizedResource(this, key) ?? string.Empty;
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
                catch (Exception error) when (ErrorPolicy.IsRecoverable(error))
                {
                    ExceptionHelper.LogError(error);
                }
            }
            SheetViewer.Source = image;
        }

        private static string GetDefaultExportFileName(Configuration configuration)
        {
            string text = "SteelsFab-1";
            if (Directory.Exists(configuration.ExportDirectoryPath.Trim()))
            {
                int num = 0;
                bool flag;
                do
                {
                    num++;
                    flag = false;
                    text = (num >= 10) ? num.ToString(CultureInfo.CurrentCulture) : ("0" + num);
                    string value = text + "1";
                    string[] files = Directory.GetFiles(configuration.ExportDirectoryPath.Trim());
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

        private async void OnExportExcelClick(object sender, RoutedEventArgs e)
        {
            if (isExporting || ExportStock is not { } export)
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
                System.Collections.ObjectModel.Collection<StockSheetInfo> entries = stockManager.StockSheetInfos;
                bool? saved = await export(GetDefaultExportFileName(configuration),
                    path => Task.Run(() => ExcelStockSheetReportHelper.CreateSheetPlan(path, entries, headers))).ConfigureAwait(true);
                if (saved == null)
                {
                    return;
                }

                if (this.IsAttachedToVisualTree())
                {
                    _ = await PresentMessage(CommonFunction.GetUIMessage(saved.Value ? "FILES_SAVED" : "OPERATION_FAILED"),
                        TextFor("ExportExcel"), MessageBoxButtons.Ok, MessageBoxIcon.Information).ConfigureAwait(true);
                }
            }
            catch (Exception error) when (ErrorPolicy.IsRecoverable(error))
            {
                ExceptionHelper.LogError(error);
                if (this.IsAttachedToVisualTree())
                {
                    _ = await PresentMessage(CommonFunction.GetUIMessage("OPERATION_FAILED"), TextFor("ExportExcel"),
                        MessageBoxButtons.Ok, MessageBoxIcon.Information).ConfigureAwait(true);
                }
            }
            finally
            {
                isExporting = false;
                busyIndicator.IsVisible = false;
                StockWorkspace.IsEnabled = true;
            }
        }

        private async void OnCreateClick(object sender, RoutedEventArgs e)
        {
            StockSheetInfo sheet = new() { MeasurementUnit = Configuration.GetConfiguration().MeasurementUnit };
            if (await EditStockSheet(sheet, creating: true).ConfigureAwait(true))
            {
                stockManager.AddStockSheet(sheet);
                stockManager.Save();
                ReloadStock();
            }
            _ = grdSheets.Focus();
        }

        private async void OnEditClick(object sender, RoutedEventArgs e)
        {
            if (SelectedStockSheetInfo is { } selected)
            {
                StockSheetInfo sheet = (StockSheetInfo)selected.Clone();
                if (await EditStockSheet(sheet, creating: false).ConfigureAwait(true))
                {
                    int index = stockManager.StockSheetInfos.IndexOf(selected);
                    if (index >= 0)
                    {
                        stockManager.StockSheetInfos[index] = sheet;
                        stockManager.Save();
                        ReloadStock();
                    }
                }
                _ = grdSheets.Focus();
            }
        }

        private async Task<bool> EditStockSheet(StockSheetInfo sheet, bool creating)
        {
            if (!StockWorkspace.IsEnabled || EditSheet is not { } edit)
            {
                return false;
            }

            StockWorkspace.IsEnabled = false;
            try
            {
                return await edit(sheet, creating).ConfigureAwait(true);
            }
            finally
            {
                StockWorkspace.IsEnabled = true;
            }
        }

        private void OnRemoveClick(object sender, RoutedEventArgs e)
        {
            if (grdSheets.SelectedItem is StockSheetInfo stockSheetInfo)
            {
                _ = stockSheetInfo.Delete();
                _ = stockManager.StockSheetInfos.Remove(stockSheetInfo);
                stockManager.Save();
                ReloadStock();
                if (stockManager.StockSheetInfos.Count > 0)
                {
                    grdSheets.SelectedIndex = 0;
                }
                _ = grdSheets.Focus();
            }
        }

        private Task<MessageBoxResult> PresentMessage(string message, string title, MessageBoxButtons buttons, MessageBoxIcon icon)
        {
            return ShowMessage is { } show
                ? show(message, title, buttons, icon)
                : TopLevel.GetTopLevel(this) is Window owner
                ? DialogHelper.ShowOwnedMessageAsync(owner, message, title, buttons, icon)
                : Task.FromResult(MessageBoxResult.Cancel);
        }

        private async Task<bool> ValidateStockSelection(StockSheetInfo sheet)
        {
            string warningTitle = CommonFunction.GetUIMessage("NOT_FOUND");
            Dictionary<int, string> machines = MachineMasterDataProvider.GetMachineMastersMachineNames();
            if (!machines.TryGetValue(sheet.MachineId, out string? machineName))
            {
                string message = string.Format(CultureInfo.CurrentCulture,
                    System.Text.CompositeFormat.Parse(CommonFunction.GetUIMessage("VALUE_NOT_FOUND_DATABASE")), sheet.MachineName, sheet.MachineId);
                _ = await PresentMessage(message, warningTitle, MessageBoxButtons.Ok, MessageBoxIcon.Warning).ConfigureAwait(true);
                return false;
            }

            Dictionary<int, string> materials = MaterialMasterDataProvider.Instance.GetMaterialMasterByMachineId(sheet.MachineId);
            if (!materials.TryGetValue(sheet.MaterialId, out string? materialName))
            {
                string message = string.Format(CultureInfo.CurrentCulture, System.Text.CompositeFormat.Parse(CommonFunction.GetUIMessage("VALUE_NOT_FOUND_DATABASE4")),
                    sheet.MaterialName, sheet.MachineName, sheet.MachineId, sheet.MaterialId);
                _ = await PresentMessage(message, warningTitle, MessageBoxButtons.Ok, MessageBoxIcon.Warning).ConfigureAwait(true);
                return false;
            }

            bool machineMatches = string.Equals(machineName, sheet.MachineName, StringComparison.Ordinal);
            bool materialMatches = string.Equals(materialName, sheet.MaterialName, StringComparison.Ordinal);
            if (!machineMatches || !materialMatches)
            {
                string description = CommonFunction.GetUIMessage("VALUE_NOT_FOUND_DATABASE3");
                string database = CommonFunction.GetUIMessage("DATABASE");
                string saved = CommonFunction.GetUIMessage("SAVED_PLATE");
                string machine = TextFor("Machine");
                string material = TextFor("Material");
                string question = !machineMatches && !materialMatches
                    ? $"{description}\n{database} : {machine} : {machineName}, {material} : {materialName}\n\n{saved} : {machine} : {sheet.MachineName}, {material} : {sheet.MaterialName}\n\n"
                    : !machineMatches
                        ? $"{description}\n{database} : {machine} : {machineName} \n\n{saved} : {machine} : {sheet.MachineName} \n\n"
                        : $"{description}\n{database} : {material} : {materialName} \n\n{saved} : {material} : {sheet.MaterialName} \n\n";
                question += CommonFunction.GetUIMessage("VALUE_NOT_FOUND_DATABASE1") + "\n" + CommonFunction.GetUIMessage("VALUE_NOT_FOUND_DATABASE2");
                if (await PresentMessage(question, warningTitle, MessageBoxButtons.YesNo, MessageBoxIcon.Warning).ConfigureAwait(true) != MessageBoxResult.Yes)
                {
                    return false;
                }
            }

            Dictionary<int, string> materialTypes = MaterialTypeDataProvider.Instance.GetMaterialTypeNames(sheet.MaterialId, sheet.MaterialThicknessId);
            if (materialTypes.Count == 0)
            {
                string message = string.Format(CultureInfo.CurrentCulture, System.Text.CompositeFormat.Parse(CommonFunction.GetUIMessage("VALUE_NOT_FOUND_DATABASE5")),
                    sheet.MaterialName, sheet.MaterialThickness);
                _ = await PresentMessage(message, warningTitle, MessageBoxButtons.Ok, MessageBoxIcon.Warning).ConfigureAwait(true);
            }
            sheet.SetMaterials(materials);
            sheet.SetMaterialTypes(materialTypes);
            return true;
        }

        private async void OnOKClick(object sender, RoutedEventArgs e)
        {
            if (!StockWorkspace.IsEnabled || SelectedStockSheetInfo is not { IsBlocked: false, Quantity: > 0 } sheet)
            {
                return;
            }

            StockWorkspace.IsEnabled = false;
            try
            {
                if (sheet.MeasurementUnit != Configuration.GetConfiguration().MeasurementUnit)
                {
                    _ = await PresentMessage(CommonFunction.GetUIMessage("STOCK_SHEET_DOES_NOT_MATCH_MEASUREMENT_UNIT"),
                        CommonFunction.GetUIMessage("ERROR"), MessageBoxButtons.Ok, MessageBoxIcon.Error).ConfigureAwait(true);
                    return;
                }
                if (!await ValidateStockSelection(sheet).ConfigureAwait(true) || !ReferenceEquals(SelectedStockSheetInfo, sheet))
                {
                    return;
                }
                if (isEnabled)
                {
                    MessageBoxResult response = await PresentMessage(CommonFunction.GetUIMessage("DO_YOU_WANT_TO_SAVE_SHEET_CHANGES"),
                        Title, MessageBoxButtons.YesNoCancel, MessageBoxIcon.Warning).ConfigureAwait(true);
                    if (response == MessageBoxResult.Yes)
                    {
                        if (!await SaveSheetChanges(sheet).ConfigureAwait(true))
                        {
                            return;
                        }
                    }
                    else if (response != MessageBoxResult.No)
                    {
                        return;
                    }
                }
                if (ReferenceEquals(SelectedStockSheetInfo, sheet))
                {
                    Accept();
                }
            }
            finally
            {
                StockWorkspace.IsEnabled = true;
                if (!Accepted)
                {
                    _ = grdSheets.Focus();
                }
            }
        }

        private void Accept()
        {
            Accepted = true;
            Finished?.Invoke();
        }

        private void OnCancelClick(object sender, RoutedEventArgs e)
        {
            Finished?.Invoke();
        }

        private void OnGrdSheetsSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            StockSheetInfo? selected = grdSheets.SelectedItem as StockSheetInfo;
            if (!ReferenceEquals(SelectedStockSheetInfo, selected))
            {
                isEnabled = false;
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
            btnSave.IsEnabled = isEnabled;
            btnOK.IsEnabled = SelectedStockSheetInfo is { IsBlocked: false, Quantity: > 0 };
            NoPreviewMessage.IsVisible = !hasSelection;
            EmptyStockMessage.IsVisible = stockManager.StockSheetInfos.Count == 0;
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

        private async void OnSaveClick(object sender, RoutedEventArgs e)
        {
            if (!isEnabled || SelectedStockSheetInfo is not StockSheetInfo sheet)
            {
                return;
            }

            btnSave.IsEnabled = false;
            try
            {
                if (await SaveSheetChanges(sheet).ConfigureAwait(true) && ReferenceEquals(SelectedStockSheetInfo, sheet))
                {
                    isEnabled = false;
                }
            }
            finally
            {
                UpdateActions();
            }
        }

        private async Task<bool> SaveSheetChanges(StockSheetInfo sheet)
        {
            if (!stockManager.StockSheetInfos.Contains(sheet))
            {
                return false;
            }
            stockManager.Save();
            _ = await PresentMessage(CommonFunction.GetUIMessage("SHEET_INFO_SAVED"), Title, MessageBoxButtons.Ok, MessageBoxIcon.Information).ConfigureAwait(true);
            return true;
        }

        private void OnMirrorHClick(object sender, RoutedEventArgs e)
        {
            MirrorSelectedSheet(CommonEnums.EFlipType.YFlip);
        }

        private void OnMirrorVClick(object sender, RoutedEventArgs e)
        {
            MirrorSelectedSheet(CommonEnums.EFlipType.XFlip);
        }

        private void MirrorSelectedSheet(CommonEnums.EFlipType axis)
        {
            if (SelectedStockSheetInfo is not StockUsedSheetInfo sheet)
            {
                return;
            }
            RectangleF bounds = new(0.0, 0.0, sheet.Width, sheet.Height);
            if (sheet.UsedPortionInfo is { } used)
            {
                FlipUsedPortion(used, axis, bounds);
            }
            FlipRemnantTexts(sheet.RemnantMarkingTexts, axis, bounds);
            SheetTransformed();
        }

        private void OnRotateCWClick(object sender, RoutedEventArgs e)
        {
            RotateSelectedSheet(clockwise: true);
        }

        private void OnRotateCCWClick(object sender, RoutedEventArgs e)
        {
            RotateSelectedSheet(clockwise: false);
        }

        private void RotateSelectedSheet(bool clockwise)
        {
            if (SelectedStockSheetInfo is not StockSheetInfo sheet)
            {
                return;
            }
            int angle = clockwise ? -90 : 90;
            UnitPoint offset = clockwise ? new UnitPoint(0, sheet.Width) : new UnitPoint(sheet.Height, 0);
            (sheet.Height, sheet.Width) = (sheet.Width, sheet.Height);
            if (sheet is StockUsedSheetInfo stockRemnant)
            {
                if (stockRemnant.UsedPortionInfo is { } used)
                {
                    RotateUsedPortion(used, angle, offset);
                }
                RotateRemnantTexts(stockRemnant.RemnantMarkingTexts, angle, offset);
            }
            SheetTransformed();
        }

        private void SheetTransformed()
        {
            RefreshPreview();
            isEnabled = true;
            btnSave.IsEnabled = true;
        }

        private void RotateRemnantTexts(List<RemnantTextMarkInfo>? remnantTextMarkInfos, double angle, UnitPoint unitPoint)
        {
            if (remnantTextMarkInfos.IsNullOrEmpty())
            {
                return;
            }
            List<TextMarkTool>? list = preview.RemnantTextTools ?? StockSheetPreview.GetRemnantTextTools(remnantTextMarkInfos);
            if (list.IsNullOrEmpty())
            {
                return;
            }
            foreach (TextMarkTool item in list)
            {
                item.RotateShape(angle, new UnitPoint(0.0, 0.0));
                if (!unitPoint.IsEmpty)
                {
                    item.Move(unitPoint);
                }
            }
            preview.RemnantTextTools = list;
        }

        private void FlipRemnantTexts(List<RemnantTextMarkInfo>? remnantTextMarkInfos, CommonEnums.EFlipType eFlipType, RectangleF rectangleF)
        {
            if (remnantTextMarkInfos.IsNullOrEmpty())
            {
                return;
            }
            double axisForFlip = MirrorHelper.GetAxisForFlip(eFlipType, rectangleF);
            List<TextMarkTool>? list = preview.RemnantTextTools ?? StockSheetPreview.GetRemnantTextTools(remnantTextMarkInfos);
            if (list.IsNullOrEmpty())
            {
                return;
            }
            foreach (TextMarkTool item in list)
            {
                if (eFlipType == CommonEnums.EFlipType.YFlip)
                {
                    foreach (CloseShapeTool textMarkCloseShape in item.TextMarkToolParam.TextMarkCloseShapes)
                    {
                        textMarkCloseShape.UpdateMeasurementsAndLocation();
                    }
                    RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(item.TextMarkToolParam.TextMarkCloseShapes.Cast<IDrawObject>().ToList());
                    UnitPoint unitPoint = RectangleHelper.RectangleCenterPoint(boundingRectangle);
                    List<CloseShapeTool> closeShapes = [];
                    item.TextMarkToolParam.TextMarkCloseShapes.ForEach(closeShape =>
                    {
                        closeShapes.Add((CloseShapeTool)closeShape.Clone());
                    });
                    foreach (CloseShapeTool otherCloseShape in closeShapes)
                    {
                        MirrorHelper.MirrorCloseShape(axisForFlip, otherCloseShape, eFlipType);
                        otherCloseShape.UpdateMeasurementsAndLocation();
                    }
                    RectangleF otherBoundingRectangle = RectangleHelper.GetBoundingRectangle(closeShapes.Cast<IDrawObject>().ToList());
                    UnitPoint otherUnitPoint = RectangleHelper.RectangleCenterPoint(otherBoundingRectangle);
                    UnitPoint offSet = otherUnitPoint - unitPoint;
                    foreach (CloseShapeTool otherTextMarkCloseShape in item.TextMarkToolParam.TextMarkCloseShapes)
                    {
                        MirrorHelper.MirrorCloseShapeForHorizontal(otherTextMarkCloseShape, unitPoint);
                        otherTextMarkCloseShape.Move(offSet);
                        otherTextMarkCloseShape.UpdateMeasurementsAndLocation();
                    }
                    continue;
                }
                foreach (CloseShapeTool secondTextMarkCloseShape in item.TextMarkToolParam.TextMarkCloseShapes)
                {
                    MirrorHelper.MirrorCloseShape(axisForFlip, secondTextMarkCloseShape, eFlipType);
                    secondTextMarkCloseShape.UpdateMeasurementsAndLocation();
                }
            }
            preview.RemnantTextTools = list;
        }

        private static void FlipUsedPortion(StockUsedPortionInfo stockUsedPortionInfo, CommonEnums.EFlipType eFlipType, RectangleF rectangleF)
        {
            MirrorHelper.MirrorDrawingObjects(stockUsedPortionInfo.GetUsedSheetDrawObjs(), eFlipType, rectangleF);
            stockUsedPortionInfo.UsedSheetPoints = [.. stockUsedPortionInfo.UsedSheetPoints.Select(unitPoints => MirrorHelper.MirrorPoints(unitPoints, eFlipType, rectangleF))];
        }

        private static void RotateUsedPortion(StockUsedPortionInfo stockUsedPortionInfo, double angle, UnitPoint offset)
        {
            List<List<UnitPoint>> usedSheetPoints = stockUsedPortionInfo.UsedSheetPoints;
            usedSheetPoints = [.. usedSheetPoints.Select(unitPoints => unitPoints.Select(firstUnitPoint =>
            {
                UnitPoint rotatedPoint = PointHelper.GetRotatedPoint(firstUnitPoint, new UnitPoint(0.0, 0.0), angle);
                return offset + rotatedPoint;
            }).ToList())];
            stockUsedPortionInfo.UsedSheetPoints = usedSheetPoints;
            stockUsedPortionInfo.GetUsedSheetDrawObjs().ForEach(drawObject =>
            {
                drawObject.RotateShape(angle, new UnitPoint(0.0, 0.0));
                drawObject.Move(offset);
            });
        }

        private void ReloadStock()
        {
            StockManager.ReInit();
            stockManager = StockManager.Current;
            grdSheets.ItemsSource = stockManager.StockSheetInfos;
            UpdateActions();
        }
    }
}
