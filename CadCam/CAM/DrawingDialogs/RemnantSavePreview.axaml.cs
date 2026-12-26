using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.CAM.Remnants;
using SteelsFab.CadCam.CAM.Sheets;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using SteelsFab.CadCam.Shared.Rendering;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using SkiaSharp;
using SteelsFab.Localization;
using Avalonia.Media;
using SteelsFab.CadCam.CAM.Rendering;

namespace SteelsFab.CadCam.CAM.DrawingDialogs
{
    internal partial class RemnantSavePreview : UserControl, IDisposable
    {
        private sealed class RemnantRegion
        {
            internal required CAMShapeTool Shape { get; init; }
            internal required SKPath Outline { get; set; }
            internal required StockUsedSheetInfo Stock { get; init; }
            internal List<UsedPortionTool> UsedPortions { get; } = [];
            internal TextTool? Label { get; set; }
        }

        private readonly StockHelper.RemnantPreview source;
        private Matrix previewTransform;
        private List<RemnantRegion>? regions;
        private RemnantRegion? selectedRegion;
        private StockUsedSheetInfo? draft;
        private UcStockSheetSaveDialog? editor;
        private Configuration? configuration;
        private Configuration LoadedConfiguration => configuration ?? throw new UnreachableException("configuration has no value.");
        private bool previewReady;
        private bool saving;

        internal Func<StockUsedSheetInfo, Task<bool>>? SaveStock { get; set; }
        internal event Action? Finished;
        internal static string? Title => LocalizedText.Get("Wpf.frmstocksheetsavedialognew.SaveRemnant");

        internal RemnantSavePreview(StockHelper.RemnantPreview sheets)
        {
            source = sheets;
            InitializeComponent();
            FlowDirection = CultureInfo.CurrentUICulture.TextInfo.IsRightToLeft ? FlowDirection.RightToLeft : FlowDirection.LeftToRight;
            DialogHelper.ApplyLocalizedResources(this, "frmstocksheetsavedialognew");
        }

        private async void OnSaveRequested(object? sender, EventArgs e)
        {
            if (saving || editor == null || SaveStock == null || draft is not { } currentDraft || selectedRegion is not { } region)
            {
                return;
            }

            saving = true;
            UcStockSheetSaveDialog activeEditor = editor;
            activeEditor.IsEnabled = false;
            try
            {
                if (await SaveStock(currentDraft).ConfigureAwait(true) && editor == activeEditor)
                {
                    region.Shape.DrawingFillColor = Colors.LightYellow.ToString("X", null);
                    CloseEditor();
                    RefreshPreview();
                }
            }
            finally
            {
                saving = false;
                if (editor == activeEditor)
                {
                    editor.IsEnabled = true;
                    editor.FocusSave();
                }
            }
        }

        private void OnCancelRequested(object? sender, EventArgs e)
        {
            CloseEditor();
        }

        private void LoadPreview(object? sender, RoutedEventArgs e)
        {
            Loaded -= LoadPreview;
            configuration = Configuration.GetConfiguration();
            BuildRegions(source);
            RefreshPreview();
            AppTheme.Changed += ThemeChanged;
        }

        internal void FocusClose()
        {
            _ = btnClose.Focus();
        }

        private void OnCloseClick(object sender, RoutedEventArgs e)
        {
            Finished?.Invoke();
        }

        private void PreviewSizeChanged(object sender, SizeChangedEventArgs e)
        {
            RefreshPreview();
        }

        private void ThemeChanged(object? sender, EventArgs e)
        {
            RefreshPreview();
        }

        public void Dispose()
        {
            Finished = null;
            AppTheme.Changed -= ThemeChanged;
            ReleaseEditor();
            foreach (RemnantRegion detail in regions ?? [])
            {
                detail.Outline.Dispose();
            }

            regions = null;
            previewReady = false;
            previewCamCanvas.Source = null;
        }

        internal bool TryDismiss()
        {
            if (saving)
            {
                return false;
            }

            if (editor == null)
            {
                return true;
            }

            CloseEditor();
            return false;
        }

        private void PreviewPointerPressed(object sender, PointerPressedEventArgs e)
        {
            if (!previewReady || (e.Pointer.Type != PointerType.Touch && !e.GetCurrentPoint(previewViewport).Properties.IsLeftButtonPressed) ||
                !previewTransform.TryInvert(out Matrix inverse))
            {
                return;
            }

            Point point = e.GetPosition(previewViewport).Transform(inverse);
            UnitPoint mousePoint = new(point.X, -point.Y);
            if (FindRegion(mousePoint) is { } region)
            {
                OpenEditor(region);
            }
        }

        private void BuildRegions(StockHelper.RemnantPreview dummyUsedSheetInfo)
        {
            if (dummyUsedSheetInfo.LatestStockUsedSheetInfos.IsNullOrEmpty())
            {
                return;
            }
            regions = [];
            StockUsedSheetInfo? oldStockUsedSheetInfo = dummyUsedSheetInfo.OldStockUsedSheetInfo;
            List<StockUsedSheetInfo> latestStockUsedSheetInfos = dummyUsedSheetInfo.LatestStockUsedSheetInfos;
            List<CloseShapeTool> reusableCloseShapes = dummyUsedSheetInfo.ReusableCloseShapes;
            List<UsedPortionTool>? usedPortions = null;
            if (oldStockUsedSheetInfo != null)
            {
                usedPortions = StockHelper.CreateUsedPortionTools(oldStockUsedSheetInfo);
            }
            foreach (StockUsedSheetInfo item in latestStockUsedSheetInfos)
            {
                List<UsedPortionTool> usedPortionTools = StockHelper.CreateUsedPortionTools(item);
                RectangleF remainingSheetBoundingBox = item.RemainingSheetBoundingBox;
                CAMShapeTool? cAMShapeTool = RemnantHelper.CreateRectangularPart(remainingSheetBoundingBox, LoadedConfiguration.BackgroundColor);
                if (cAMShapeTool == null)
                {
                    continue;
                }
                SKPath geometry = ShapeClippingHelper.CreatePath(CanvasContour.DescribeCamContours(cAMShapeTool));
                RemnantRegion region = new() { Shape = cAMShapeTool, Outline = geometry, Stock = item };
                regions.Add(region);
                CloseShapeTool? closeShape = null;
                int num = latestStockUsedSheetInfos.IndexOf(item);
                if (reusableCloseShapes != null && num < reusableCloseShapes.Count)
                {
                    closeShape = reusableCloseShapes[num];
                }
                foreach (UsedPortionTool usedPortion in usedPortionTools)
                {
                    region.UsedPortions.Add(usedPortion);
                    using SKPath cut = ShapeClippingHelper.CreatePath(CanvasContour.DescribeCamContours(usedPortion));
                    ShapeClippingHelper.Exclude(geometry, cut);
                }
                if (closeShape != null && reusableCloseShapes != null)
                {
                    List<CloseShapeTool> closeShapes = [.. reusableCloseShapes.Where(closeShapeTool2 => closeShapeTool2 != closeShape)];
                    if (!closeShapes.IsNullOrEmpty())
                    {
                        foreach (CloseShapeTool otherCloseShape in closeShapes)
                        {
                            using SKPath cut = ShapeClippingHelper.CreatePath(CanvasContour.DescribeCadContours(otherCloseShape));
                            ShapeClippingHelper.Exclude(geometry, cut);
                        }
                    }
                }
                List<UsedPortionTool>? overlappingUsedPortions = FindOverlappingUsedPortions(cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer(), usedPortions);
                if (!overlappingUsedPortions.IsNullOrEmpty())
                {
                    region.UsedPortions.AddRange(overlappingUsedPortions);
                    foreach (UsedPortionTool otherUsedPortion in overlappingUsedPortions)
                    {
                        using SKPath cut = ShapeClippingHelper.CreatePath(CanvasContour.DescribeCamContours(otherUsedPortion));
                        ShapeClippingHelper.Exclude(geometry, cut);
                    }
                    item.UsedPortionInfo = StockHelper.CreateUsedPortionInfo(region.UsedPortions);
                }
                if (geometry.IsEmpty && usedPortionTools.IsNullOrEmpty() && overlappingUsedPortions.IsNullOrEmpty())
                {
                    geometry.Dispose();
                    region.Outline = ShapeClippingHelper.CreatePath(CanvasContour.DescribeCamContours(cAMShapeTool));
                }
            }
            foreach (RemnantRegion detail in regions)
            {
                UpdateRemainingOutline(detail);
            }
            foreach (RemnantRegion stockSheetDetail in regions)
            {
                if (!stockSheetDetail.Outline.IsEmpty)
                {
                    stockSheetDetail.Label = RemnantHelper.CreateStockSizeLabel(stockSheetDetail.Outline,
                        stockSheetDetail.Stock.RemainingSheetBoundingBox);
                }
            }
        }

        private void UpdateRemainingOutline(RemnantRegion detail)
        {
            List<CloseShapeTool> contours = CloseShapeTool.CreateCloseShapesFromContours(ShapeClippingHelper.GetStockContours(detail.Outline));
            if (contours.Count == 0)
            {
                return;
            }
            StockUsedSheetInfo stockUsedSheetInfo = detail.Stock;
            CloseShapeTool? closeShapeTool = RemnantHelper.FindContourSharingCorners(stockUsedSheetInfo.RemainingSheetBoundingBox, contours);
            if (closeShapeTool == null)
            {
                return;
            }
            CAMShapeTool? cAMShapeTool2 = RemnantHelper.CreateRectangularPart(stockUsedSheetInfo.RemainingSheetBoundingBox, LoadedConfiguration.BackgroundColor);
            if (cAMShapeTool2 == null)
            {
                return;
            }
            using SKPath pathGeometry = ShapeClippingHelper.CreatePath(CanvasContour.DescribeCamContours(cAMShapeTool2));
            using SKPath outer = ShapeClippingHelper.CreatePath(CanvasContour.DescribeCadContours(closeShapeTool));
            ShapeClippingHelper.Exclude(pathGeometry, outer);
            if (pathGeometry.IsEmpty)
            {
                return;
            }
            List<CloseShapeTool> closeShapesFromContours = CloseShapeTool.CreateCloseShapesFromContours(ShapeClippingHelper.GetStockContours(pathGeometry));
            if (closeShapesFromContours == null || closeShapesFromContours.Count == 0)
            {
                return;
            }
            List<UsedPortionTool> usedPortionTools = StockHelper.CreateUsedPortionTools(stockUsedSheetInfo);
            using SKPath geometry2 = ShapeClippingHelper.CreatePath(CanvasContour.DescribeCamContours(cAMShapeTool2));
            foreach (CloseShapeTool closedShapeOuterLayer in closeShapesFromContours)
            {
                UsedPortionTool usedPortionTool = new();
                usedPortionTool.CAMShapeParam.ClosedShapeOuterLayer = closedShapeOuterLayer;
                usedPortionTool.UpdateShapeLocation();
                usedPortionTools.Add(usedPortionTool);
                using SKPath cut = ShapeClippingHelper.CreatePath(CanvasContour.DescribeCadContours(closedShapeOuterLayer));
                ShapeClippingHelper.Exclude(geometry2, cut);
            }
            foreach (UsedPortionTool usedPortion in usedPortionTools)
            {
                using SKPath cut = ShapeClippingHelper.CreatePath(CanvasContour.DescribeCamContours(usedPortion));
                if (ShapeClippingHelper.IsInside(cut, geometry2))
                {
                    ShapeClippingHelper.Exclude(geometry2, cut);
                }
            }
            if (!geometry2.IsEmpty)
            {
                detail.Outline.Dispose();
                detail.Outline = new SKPath(geometry2);
            }
            stockUsedSheetInfo.UsedPortionInfo = StockHelper.CreateUsedPortionInfo(usedPortionTools);
        }

        private void RefreshPreview()
        {
            if (regions == null)
            {
                return;
            }

            Size viewport = previewViewport.Bounds.Size;
            RectangleF sheetBounds = source.SheetRectangle;
            Rect sheet = new(sheetBounds.Left, -sheetBounds.Bottom, sheetBounds.Width, sheetBounds.Height);
            Configuration settings = LoadedConfiguration;
            bool rotated = settings.SheetPosition == CommonEnums.SheetPosition.Type2;
            previewTransform = StockSheetPreview.CreateTransform(sheet, viewport, rotated, out double scale);
            previewReady = double.IsFinite(scale) && scale > 0;
            if (!previewReady)
            {
                previewCamCanvas.Source = null;
                return;
            }

            DisplayColors colors = new(settings, screen: true);
            Pen outline = new(colors.GetBrush(colors.DrawingColor), 1 / scale);
            Pen marking = new(colors.GetBrush(colors.MarkingColor), 1 / scale);
            Dictionary<string, IBrush> partBrushes = [];
            string defaultFill = settings.BackgroundColor.ToString("X", null);
            DrawingGroup drawing = new();
            using (DrawingContext context = drawing.Open())
            {
                Rect bounds = new(viewport);
                context.FillRectangle(Brushes.Transparent, bounds);
                using DrawingContext.PushedState clip = context.PushClip(bounds);
                using DrawingContext.PushedState world = context.PushTransform(previewTransform);
                context.DrawRectangle(null, outline, sheet);
                foreach (RemnantRegion stockSheetDetail in regions)
                {
                    string? fillColor = stockSheetDetail.Shape.DrawingFillColor;
                    IBrush fill = string.Equals(fillColor, defaultFill, StringComparison.Ordinal)
                        ? colors.GetBrush(colors.SheetColor)
                        : CamGeometry.PartBrush(partBrushes, fillColor);
                    if (!stockSheetDetail.Outline.IsEmpty)
                    {
                        context.DrawGeometry(fill, outline, ShapeClippingHelper.ToGeometry(stockSheetDetail.Outline));
                    }

                    if (stockSheetDetail.Label is { } label)
                    {
                        Color ink = fill is ISolidColorBrush solid
                            ? CanvasTheme.Ink(colors.DrawingColor, solid.Color)
                            : colors.DrawingColor;
                        CanvasObjectDrawing.Draw(context, label, new Pen(colors.GetBrush(ink), 1 / scale));
                    }
                }
                foreach (TextMarkTool text in source.RemnantMarkingTextInfos ?? [])
                {
                    foreach (CloseShapeTool contour in text.TextMarkToolParam.TextMarkCloseShapes)
                    {
                        CanvasObjectDrawing.Draw(context, contour, marking);
                    }
                }
            }
            previewCamCanvas.Source = new DrawingImage { Drawing = drawing };
        }

        private static StockUsedSheetInfo MoveUsedPortionsToLocalOrigin(StockUsedSheetInfo stockUsedSheetInfo)
        {
            UnitPoint unitPoint = new(0.0 - stockUsedSheetInfo.RemainingSheetBoundingBox.Left, 0.0 - stockUsedSheetInfo.RemainingSheetBoundingBox.Top);
            if (stockUsedSheetInfo.UsedPortionInfo is not { } usedPortionInfo)
            {
                return stockUsedSheetInfo;
            }

            for (int i = 0; i < usedPortionInfo.UsedSheetPoints.Count; i++)
            {
                for (int j = 0; j < usedPortionInfo.UsedSheetPoints[i].Count; j++)
                {
                    usedPortionInfo.UsedSheetPoints[i][j] = usedPortionInfo.UsedSheetPoints[i][j] + unitPoint;
                }
            }
            return stockUsedSheetInfo;
        }

        private static List<UsedPortionTool>? FindOverlappingUsedPortions(CloseShapeTool closeShape, List<UsedPortionTool>? usedPortions)
        {
            if (usedPortions.IsNullOrEmpty())
            {
                return null;
            }
            List<UsedPortionTool> list = [];
            foreach (UsedPortionTool item in usedPortions)
            {
                RectangleTool rectangle = RectangleTool.GetRectangle(new RectangleParameter(new UnitPoint(item.BoundingBox.Left, item.BoundingBox.Top), item.BoundingBox.Width, item.BoundingBox.Height));
                CloseShapeTool closeShapeTool = CloseShapeTool.CreateCloseShapeFromDrawObject(rectangle);
                if (CanvasCommandHelper.CheckIntersection(closeShapeTool, null, closeShape, null, checkMovingBothSides: false, movingHasBottomBevel: false, checkBothSideShapes: false, fixedHasBottomBevel: false) != IntersectionDetectionHelper.IntersectionResult.NoIntersection)
                {
                    list.Add(item);
                }
            }
            return list;
        }

        private RemnantRegion? FindRegion(UnitPoint unitPoint)
        {
            foreach (RemnantRegion stockSheetDetail in regions ?? [])
            {
                SKPath geometry = stockSheetDetail.Outline;
                if (geometry.Contains((float)unitPoint.XWhole, (float)-unitPoint.YWhole))
                {
                    return stockSheetDetail;
                }
            }
            return null;
        }

        private void OpenEditor(RemnantRegion region)
        {
            StockUsedPortionInfo? stockUsedPortionInfo = null;
            CAMShapeTool? cAMShapeTool = RemnantHelper.CreateRectangularPart(region.Stock.RemainingSheetBoundingBox, Colors.White);
            if (cAMShapeTool != null)
            {
                using SKPath pathGeometry = ShapeClippingHelper.CreatePath(CanvasContour.DescribeCamContours(cAMShapeTool));
                ShapeClippingHelper.Exclude(pathGeometry, region.Outline);
                if (!pathGeometry.IsEmpty)
                {
                    List<CloseShapeTool> list = CloseShapeTool.CreateCloseShapesFromContours(ShapeClippingHelper.GetStockContours(pathGeometry));
                    if (list != null && list.Count > 0)
                    {
                        List<UsedPortionTool>? usedPortions = StockHelper.CreateRemnantPortions(list, null);
                        if (usedPortions != null && usedPortions.Count > 0)
                        {
                            stockUsedPortionInfo = StockHelper.CreateUsedPortionInfo(usedPortions);
                        }
                    }
                }
            }
            if (region.Stock.Clone() is not StockUsedSheetInfo stockUsedSheetInfo)
            {
                return;
            }
            if (stockUsedPortionInfo != null)
            {
                stockUsedSheetInfo.UsedPortionInfo = stockUsedPortionInfo;
            }
            selectedRegion = region;
            draft = MoveUsedPortionsToLocalOrigin(stockUsedSheetInfo);
            pnlPreviewCanvas.IsVisible = false;
            pnlSaveDialog.IsVisible = true;
            editor = new UcStockSheetSaveDialog();
            editor.Classes.Set("touch", Classes.Contains("touch"));
            editor.ExecuteOkMethod += OnSaveRequested;
            editor.ExecuteCancelMethod += OnCancelRequested;
            editor.UpdateStockUsedSheetInfo(draft);
            pnlSaveDialog.Children.Add(editor);
        }

        private void CloseEditor()
        {
            ReleaseEditor();
            pnlSaveDialog.IsVisible = false;
            pnlPreviewCanvas.IsVisible = true;
            FocusClose();
        }

        private void ReleaseEditor()
        {
            if (editor == null)
            {
                return;
            }

            editor.ExecuteOkMethod -= OnSaveRequested;
            editor.ExecuteCancelMethod -= OnCancelRequested;
            pnlSaveDialog.Children.Clear();
            editor = null;
            selectedRegion = null;
            draft = null;
        }
    }
}
