using SteelsFab.CadCam.CAM.Remnants;
using SteelsFab.CadCam.CAM.Sheets;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Interactivity;

namespace SteelsFab.CadCam.CAM.DrawingDialogs
{
    internal partial class UcStockSheetSaveDialog : UserControl
    {
        private StockUsedSheetInfo? _SelectedStockSheetInfo;

        public event EventHandler? ExecuteOkMethod;
        public event EventHandler? ExecuteCancelMethod;

        public UcStockSheetSaveDialog()
        {
            InitializeComponent();
            DialogHelper.ApplyLocalizedResources(this, "ucstocksheetsavedialog");
        }

        public void UpdateStockUsedSheetInfo(StockUsedSheetInfo stockUsedSheetInfo1)
        {
            _SelectedStockSheetInfo = stockUsedSheetInfo1;
            DataContext = stockUsedSheetInfo1;
            imgPrev.SheetInfo = stockUsedSheetInfo1;
        }

        private void OnFrmMainLoaded(object sender, RoutedEventArgs e)
        {
            _ = Classes.Contains("touch") ? btnCancel.Focus() : txtSheetCode.Focus();
        }

        internal void FocusSave()
        {
            _ = btnOK.Focus();
        }

        private void EditorSizeChanged(object sender, SizeChangedEventArgs e)
        {
            editorActions.Classes.Set("compact", e.NewSize.Width < 400);
            if (!Classes.Contains("touch") || !e.HeightChanged)
            {
                return;
            }

            const double minimumEditorHeight = 235;
            bool needsScroll = e.NewSize.Height < minimumEditorHeight;
            editorBody.Height = needsScroll ? minimumEditorHeight : double.NaN;
            editorScroll.VerticalScrollBarVisibility = needsScroll ? ScrollBarVisibility.Auto : ScrollBarVisibility.Disabled;
        }

        private void OnSheetCodeTextChanged(object sender, TextChangedEventArgs e)
        {
            btnOK.IsEnabled = !string.IsNullOrWhiteSpace(txtSheetCode.Text);
        }

        private void OnOKClick(object sender, RoutedEventArgs e)
        {
            if (_SelectedStockSheetInfo == null || string.IsNullOrWhiteSpace(txtSheetCode.Text))
            {
                return;
            }

            _SelectedStockSheetInfo.RemnantMarkingTexts = imgPrev.CloneRemnantMarkingInfo ?? [];
            ExecuteOkMethod?.Invoke(this, EventArgs.Empty);
        }

        private void OnCancelClick(object sender, RoutedEventArgs e)
        {
            ExecuteCancelMethod?.Invoke(this, EventArgs.Empty);
        }

        private void OnMirrorHClick(object sender, RoutedEventArgs e)
        {
            StockUsedSheetInfo selected = _SelectedStockSheetInfo ?? throw new UnreachableException("_SelectedStockSheetInfo has no value.");
            RectangleF rectangleF_ = new(0.0, 0.0, selected.Width, selected.Height);
            if (selected.UsedPortionInfo is { } usedPortionInfo)
            {
                Method2(usedPortionInfo, CommonEnums.EFlipType.YFlip, rectangleF_);
            }
            Method_1(selected.RemnantMarkingTexts, CommonEnums.EFlipType.YFlip, rectangleF_);
            imgPrev.Invalidate();
        }

        private void OnMirrorVClick(object sender, RoutedEventArgs e)
        {
            StockUsedSheetInfo selected = _SelectedStockSheetInfo ?? throw new UnreachableException("_SelectedStockSheetInfo has no value.");
            RectangleF rectangleF_ = new(0.0, 0.0, selected.Width, selected.Height);
            if (selected.UsedPortionInfo is { } usedPortionInfo)
            {
                Method2(usedPortionInfo, CommonEnums.EFlipType.XFlip, rectangleF_);
            }
            Method_1(selected.RemnantMarkingTexts, CommonEnums.EFlipType.XFlip, rectangleF_);
            imgPrev.Invalidate();
        }

        private void OnRotateCWClick(object sender, RoutedEventArgs e)
        {
            StockUsedSheetInfo selected = _SelectedStockSheetInfo ?? throw new UnreachableException("_SelectedStockSheetInfo has no value.");
            int num = -90;
            UnitPoint unitPoint_ = new(0.0, selected.Width);
            (selected.Height, selected.Width) = (selected.Width, selected.Height);
            if (selected.UsedPortionInfo is { } usedPortionInfo)
            {
                Method3(usedPortionInfo, -90.0, unitPoint_);
            }
            if (!selected.RemnantMarkingTexts.IsNullOrEmpty())
            {
                Method0(selected.RemnantMarkingTexts, num, unitPoint_);
            }
            imgPrev.Invalidate();
        }

        private void OnRotateCCWClick(object sender, RoutedEventArgs e)
        {
            StockUsedSheetInfo selected = _SelectedStockSheetInfo ?? throw new UnreachableException("_SelectedStockSheetInfo has no value.");
            int num = 90;
            UnitPoint unitPoint_ = new(selected.Height, 0.0);
            (selected.Height, selected.Width) = (selected.Width, selected.Height);
            if (selected.UsedPortionInfo is { } usedPortionInfo)
            {
                Method3(usedPortionInfo, 90.0, unitPoint_);
            }
            if (!selected.RemnantMarkingTexts.IsNullOrEmpty())
            {
                Method0(selected.RemnantMarkingTexts, num, unitPoint_);
            }
            imgPrev.Invalidate();
        }

        private void Method0(List<RemnantTextMarkInfo> list_0, double double_0, UnitPoint unitPoint_0)
        {
            if (list_0.IsNullOrEmpty())
            {
                return;
            }
            List<TextMarkTool>? list = imgPrev.RemnantTextTools ?? UcStockSheetImage.GetRemnantTextTools(list_0);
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
            imgPrev.RemnantTextTools = list;
        }

        private void Method_1(List<RemnantTextMarkInfo>? list_0, CommonEnums.EFlipType eFlipType_0, RectangleF rectangleF_0)
        {
            if (list_0.IsNullOrEmpty())
            {
                return;
            }
            double axisForFlip = MirrorHelper.GetAxisForFlip(eFlipType_0, rectangleF_0);
            List<TextMarkTool>? list = imgPrev.RemnantTextTools ?? UcStockSheetImage.GetRemnantTextTools(list_0);
            if (list.IsNullOrEmpty())
            {
                return;
            }
            foreach (TextMarkTool item in list)
            {
                if (eFlipType_0 == CommonEnums.EFlipType.YFlip)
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
            imgPrev.RemnantTextTools = list;
        }

        private static void Method2(StockUsedPortionInfo stockUsedPortionInfo_0, CommonEnums.EFlipType eFlipType_0, RectangleF rectangleF_0)
        {
            MirrorHelper.MirrorDrawingObjects(stockUsedPortionInfo_0.GetUsedSheetDrawObjs(), eFlipType_0, rectangleF_0);
            stockUsedPortionInfo_0.UsedSheetPoints = [.. stockUsedPortionInfo_0.UsedSheetPoints.Select(list_0 => MirrorHelper.MirrorPoints(list_0, eFlipType_0, rectangleF_0))];
        }

        private static void Method3(StockUsedPortionInfo stockUsedPortionInfo_0, double double_0, UnitPoint unitPoint_0)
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

    }
}
