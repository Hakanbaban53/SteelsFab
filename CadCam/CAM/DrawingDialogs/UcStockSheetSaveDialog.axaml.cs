using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Interactivity;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.DrawingGeometry;

namespace SteelsCAM.CadCam.DrawingDialogs
{
    public partial class UcStockSheetSaveDialog : UserControl
    {
        private StockUsedSheetInfo _SelectedStockSheetInfo;

        public event EventHandler ExecuteOkMethod;
        public event EventHandler ExecuteCancelMethod;

        public UcStockSheetSaveDialog()
        {
            InitializeComponent();
            DialogHelper.ApplyLocalizedResources(this, "ucstocksheetsavedialog");
        }

        public void UpdateStockUsedSheetInfo(StockUsedSheetInfo stockUsedSheetInfo_1)
        {
            _SelectedStockSheetInfo = stockUsedSheetInfo_1;
            DataContext = _SelectedStockSheetInfo;
            imgPrev.SheetInfo = _SelectedStockSheetInfo;
        }

        private void frmMain_Loaded(object sender, RoutedEventArgs e)
        {
            if (Classes.Contains("touch"))
            {
                btnCancel.Focus();
            }
            else
            {
                txtSheetCode.Focus();
            }
        }

        internal void FocusSave() => btnOK.Focus();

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

        private void txtSheetCode_TextChanged(object sender, TextChangedEventArgs e)
        {
            btnOK.IsEnabled = !string.IsNullOrWhiteSpace(txtSheetCode.Text);
        }

        private void btnOK_Click(object sender, RoutedEventArgs e)
        {
            if (_SelectedStockSheetInfo == null || string.IsNullOrWhiteSpace(txtSheetCode.Text))
            {
                return;
            }

            _SelectedStockSheetInfo.RemnantMarkingTexts = imgPrev.CloneRemnantMarkingInfo;
            ExecuteOkMethod?.Invoke(this, EventArgs.Empty);
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            ExecuteCancelMethod?.Invoke(this, EventArgs.Empty);
        }

        private void btnMirrorH_Click(object sender, RoutedEventArgs e)
        {
            RectangleF rectangleF_ = new(0.0, 0.0, _SelectedStockSheetInfo.Width, _SelectedStockSheetInfo.Height);
            _ = _SelectedStockSheetInfo.UsedPortionInfo;
            method_2(_SelectedStockSheetInfo.UsedPortionInfo, CommonEnums.eFlipType.YFlip, rectangleF_);
            method_1(_SelectedStockSheetInfo.RemnantMarkingTexts, CommonEnums.eFlipType.YFlip, rectangleF_);
            imgPrev.Invalidate();
        }

        private void btnMirrorV_Click(object sender, RoutedEventArgs e)
        {
            RectangleF rectangleF_ = new(0.0, 0.0, _SelectedStockSheetInfo.Width, _SelectedStockSheetInfo.Height);
            method_2(_SelectedStockSheetInfo.UsedPortionInfo, CommonEnums.eFlipType.XFlip, rectangleF_);
            method_1(_SelectedStockSheetInfo.RemnantMarkingTexts, CommonEnums.eFlipType.XFlip, rectangleF_);
            imgPrev.Invalidate();
        }

        private void btnRotateCW_Click(object sender, RoutedEventArgs e)
        {
            int num = -90;
            UnitPoint unitPoint_ = new(0.0, _SelectedStockSheetInfo.Width);
            double width = _SelectedStockSheetInfo.Width;
            _SelectedStockSheetInfo.Width = _SelectedStockSheetInfo.Height;
            _SelectedStockSheetInfo.Height = width;
            method_3(_SelectedStockSheetInfo.UsedPortionInfo, -90.0, unitPoint_);
            if (!_SelectedStockSheetInfo.RemnantMarkingTexts.IsNullOrEmpty())
            {
                method_0(_SelectedStockSheetInfo.RemnantMarkingTexts, num, unitPoint_);
            }
            imgPrev.Invalidate();
        }

        private void btnRotateCCW_Click(object sender, RoutedEventArgs e)
        {
            int num = 90;
            UnitPoint unitPoint_ = new(_SelectedStockSheetInfo.Height, 0.0);
            double width = _SelectedStockSheetInfo.Width;
            _SelectedStockSheetInfo.Width = _SelectedStockSheetInfo.Height;
            _SelectedStockSheetInfo.Height = width;
            method_3(_SelectedStockSheetInfo.UsedPortionInfo, 90.0, unitPoint_);
            if (!_SelectedStockSheetInfo.RemnantMarkingTexts.IsNullOrEmpty())
            {
                method_0(_SelectedStockSheetInfo.RemnantMarkingTexts, num, unitPoint_);
            }
            imgPrev.Invalidate();
        }

        private void method_0(List<RemnantTextMarkInfo> list_0, double double_0, UnitPoint unitPoint_0)
        {
            if (list_0.IsNullOrEmpty())
            {
                return;
            }
            List<TextMarkTool> list = imgPrev.RemnantTextTools ?? imgPrev.GetRemnantTextTools(list_0);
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

        private void method_1(List<RemnantTextMarkInfo> list_0, CommonEnums.eFlipType eFlipType_0, RectangleF rectangleF_0)
        {
            if (list_0.IsNullOrEmpty())
            {
                return;
            }
            double axisForFlip = MirrorHelper.GetAxisForFlip(eFlipType_0, rectangleF_0);
            List<TextMarkTool> list = imgPrev.RemnantTextTools ?? imgPrev.GetRemnantTextTools(list_0);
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
                    List<CloseShapeTool> list_1 = new();
                    item.TextMarkToolParam.TextMarkCloseShapes.ForEach((CloseShapeTool closeShapeTool_0) =>
                    {
                        list_1.Add(closeShapeTool_0.Clone() as CloseShapeTool);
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
                    RectangleHelper.RectangleCenterPoint(boundingRectangle3);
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

        private void method_2(StockUsedPortionInfo stockUsedPortionInfo_0, CommonEnums.eFlipType eFlipType_0, RectangleF rectangleF_0)
        {
            MirrorHelper.MirrorDrawingObjects(stockUsedPortionInfo_0.GetUsedSheetDrawObjs(), eFlipType_0, rectangleF_0);
            stockUsedPortionInfo_0.UsedSheetPoints = stockUsedPortionInfo_0.UsedSheetPoints.Select((List<UnitPoint> list_0) => MirrorHelper.MirrorPoints(list_0, eFlipType_0, rectangleF_0)).ToList();
        }

        private void method_3(StockUsedPortionInfo stockUsedPortionInfo_0, double double_0, UnitPoint unitPoint_0)
        {
            List<List<UnitPoint>> usedSheetPoints = stockUsedPortionInfo_0.UsedSheetPoints;
            usedSheetPoints = usedSheetPoints.Select((List<UnitPoint> list_0) => list_0.Select((UnitPoint unitPoint_1) =>
            {
                UnitPoint rotatedPoint = PointHelper.GetRotatedPoint(unitPoint_1, new UnitPoint(0.0, 0.0), double_0);
                return unitPoint_0 + rotatedPoint;
            }).ToList()).ToList();
            stockUsedPortionInfo_0.UsedSheetPoints = usedSheetPoints;
            stockUsedPortionInfo_0.GetUsedSheetDrawObjs().ForEach((IDrawObject idrawObject_0) =>
            {
                idrawObject_0.RotateShape(double_0, new UnitPoint(0.0, 0.0));
                idrawObject_0.Move(unitPoint_0);
            });
        }

    }
}
