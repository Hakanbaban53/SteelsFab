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

        public void UpdateStockUsedSheetInfo(StockUsedSheetInfo stockUsedSheetInfo)
        {
            _SelectedStockSheetInfo = stockUsedSheetInfo;
            DataContext = stockUsedSheetInfo;
            imgPrev.SheetInfo = stockUsedSheetInfo;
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
            RectangleF rectangleF = new(0.0, 0.0, selected.Width, selected.Height);
            if (selected.UsedPortionInfo is { } usedPortionInfo)
            {
                FlipUsedPortion(usedPortionInfo, CommonEnums.EFlipType.YFlip, rectangleF);
            }
            FlipRemnantTexts(selected.RemnantMarkingTexts, CommonEnums.EFlipType.YFlip, rectangleF);
            imgPrev.Invalidate();
        }

        private void OnMirrorVClick(object sender, RoutedEventArgs e)
        {
            StockUsedSheetInfo selected = _SelectedStockSheetInfo ?? throw new UnreachableException("_SelectedStockSheetInfo has no value.");
            RectangleF rectangleF = new(0.0, 0.0, selected.Width, selected.Height);
            if (selected.UsedPortionInfo is { } usedPortionInfo)
            {
                FlipUsedPortion(usedPortionInfo, CommonEnums.EFlipType.XFlip, rectangleF);
            }
            FlipRemnantTexts(selected.RemnantMarkingTexts, CommonEnums.EFlipType.XFlip, rectangleF);
            imgPrev.Invalidate();
        }

        private void OnRotateCWClick(object sender, RoutedEventArgs e)
        {
            StockUsedSheetInfo selected = _SelectedStockSheetInfo ?? throw new UnreachableException("_SelectedStockSheetInfo has no value.");
            int num = -90;
            UnitPoint offSet = new(0.0, selected.Width);
            (selected.Height, selected.Width) = (selected.Width, selected.Height);
            if (selected.UsedPortionInfo is { } usedPortionInfo)
            {
                RotateUsedPortion(usedPortionInfo, -90.0, offSet);
            }
            if (!selected.RemnantMarkingTexts.IsNullOrEmpty())
            {
                RotateRemnantTexts(selected.RemnantMarkingTexts, num, offSet);
            }
            imgPrev.Invalidate();
        }

        private void OnRotateCCWClick(object sender, RoutedEventArgs e)
        {
            StockUsedSheetInfo selected = _SelectedStockSheetInfo ?? throw new UnreachableException("_SelectedStockSheetInfo has no value.");
            int num = 90;
            UnitPoint offSet = new(selected.Height, 0.0);
            (selected.Height, selected.Width) = (selected.Width, selected.Height);
            if (selected.UsedPortionInfo is { } usedPortionInfo)
            {
                RotateUsedPortion(usedPortionInfo, 90.0, offSet);
            }
            if (!selected.RemnantMarkingTexts.IsNullOrEmpty())
            {
                RotateRemnantTexts(selected.RemnantMarkingTexts, num, offSet);
            }
            imgPrev.Invalidate();
        }

        private void RotateRemnantTexts(List<RemnantTextMarkInfo> remnantTextMarkInfos, double num, UnitPoint unitPoint)
        {
            if (remnantTextMarkInfos.IsNullOrEmpty())
            {
                return;
            }
            List<TextMarkTool>? list = imgPrev.RemnantTextTools ?? UcStockSheetImage.GetRemnantTextTools(remnantTextMarkInfos);
            if (list.IsNullOrEmpty())
            {
                return;
            }
            foreach (TextMarkTool item in list)
            {
                item.RotateShape(num, new UnitPoint(0.0, 0.0));
                if (!unitPoint.IsEmpty)
                {
                    item.Move(unitPoint);
                }
            }
            imgPrev.RemnantTextTools = list;
        }

        private void FlipRemnantTexts(List<RemnantTextMarkInfo>? remnantTextMarkInfos, CommonEnums.EFlipType eFlipType, RectangleF rectangleF)
        {
            if (remnantTextMarkInfos.IsNullOrEmpty())
            {
                return;
            }
            double axisForFlip = MirrorHelper.GetAxisForFlip(eFlipType, rectangleF);
            List<TextMarkTool>? list = imgPrev.RemnantTextTools ?? UcStockSheetImage.GetRemnantTextTools(remnantTextMarkInfos);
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
                    RectangleF secondBoundingRectangle = RectangleHelper.GetBoundingRectangle(item.TextMarkToolParam.TextMarkCloseShapes.Cast<IDrawObject>().ToList());
                    _ = RectangleHelper.RectangleCenterPoint(secondBoundingRectangle);
                    continue;
                }
                foreach (CloseShapeTool secondTextMarkCloseShape in item.TextMarkToolParam.TextMarkCloseShapes)
                {
                    MirrorHelper.MirrorCloseShape(axisForFlip, secondTextMarkCloseShape, eFlipType);
                    secondTextMarkCloseShape.UpdateMeasurementsAndLocation();
                }
            }
            imgPrev.RemnantTextTools = list;
        }

        private static void FlipUsedPortion(StockUsedPortionInfo stockUsedPortionInfo, CommonEnums.EFlipType eFlipType, RectangleF rectangleF)
        {
            MirrorHelper.MirrorDrawingObjects(stockUsedPortionInfo.GetUsedSheetDrawObjs(), eFlipType, rectangleF);
            stockUsedPortionInfo.UsedSheetPoints = [.. stockUsedPortionInfo.UsedSheetPoints.Select(unitPoints => MirrorHelper.MirrorPoints(unitPoints, eFlipType, rectangleF))];
        }

        internal static void RotateUsedPortion(StockUsedPortionInfo stockUsedPortionInfo, double degree, UnitPoint offSet)
        {
            List<List<UnitPoint>> usedSheetPoints = stockUsedPortionInfo.UsedSheetPoints;
            usedSheetPoints = [.. usedSheetPoints.Select(unitPoints => unitPoints.Select(firstUnitPoint =>
            {
                UnitPoint rotatedPoint = PointHelper.GetRotatedPoint(firstUnitPoint, new UnitPoint(0.0, 0.0), degree);
                return offSet + rotatedPoint;
            }).ToList())];
            stockUsedPortionInfo.UsedSheetPoints = usedSheetPoints;
            stockUsedPortionInfo.GetUsedSheetDrawObjs().ForEach(drawObject =>
            {
                drawObject.RotateShape(degree, new UnitPoint(0.0, 0.0));
                drawObject.Move(offSet);
            });
        }

    }
}
