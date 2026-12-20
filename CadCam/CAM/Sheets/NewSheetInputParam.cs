using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.VisualTree;
using SteelsCAM.CadCam.Rendering;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.DrawingDialogs;
using SteelsCAM.DrawingGeometry;
using Avalonia.Media;

namespace SteelsCAM.CadCam
{
    public class NewSheetInputParam
    {
        [CompilerGenerated]
        private double double_0;

        [CompilerGenerated]
        private double double_1;

        [CompilerGenerated]
        private StockSheetInfo stockSheetInfo_0;

        [CompilerGenerated]
        private bool bool_0;

        [CompilerGenerated]
        private bool bool_1;

        [LocalizedDisplayName("Length")]
        [MaxDoubleValueLength(7)]
        [LocCategory("")]
        [GreaterThanZeroValue]
        [LocalizedDescription("ENTER_SHEET_SIZE")]
        public double Width
        {
            [CompilerGenerated]
            get
            {
                return double_0;
            }
            [CompilerGenerated]
            set
            {
                double_0 = value;
            }
        }

        [GreaterThanZeroValue]
        [LocalizedDescription("ENTER_SHEET_SIZE")]
        [MaxDoubleValueLength(7)]
        [LocalizedDisplayName("Width")]
        [LocCategory("")]
        public double Height
        {
            [CompilerGenerated]
            get
            {
                return double_1;
            }
            [CompilerGenerated]
            set
            {
                double_1 = value;
            }
        }

        public StockSheetInfo SelectedStockSheetInfo
        {
            [CompilerGenerated]
            get
            {
                return stockSheetInfo_0;
            }
            [CompilerGenerated]
            set
            {
                stockSheetInfo_0 = value;
            }
        }

        public bool HasSheetStock
        {
            [CompilerGenerated]
            get
            {
                return bool_0;
            }
            [CompilerGenerated]
            set
            {
                bool_0 = value;
            }
        }

        public bool IsDXFSheet
        {
            [CompilerGenerated]
            get
            {
                return bool_1;
            }
            [CompilerGenerated]
            set
            {
                bool_1 = value;
            }
        }

        [LocalizedDisplayName("STOCK_MANAGEMENT")]
        [LocCategory("STOCK_MANAGEMENT")]
        private async void method_0(object sender, RoutedEventArgs e)
        {
            if (((Control)sender).FindAncestorOfType<DrawingInputForm>()?.SelectStock is { } select)
            {
                await select();
            }
        }

        [LocalizedDisplayName("ImportDxf")]
        [LocCategory("ImportDxf")]
        private async void method_1(object sender, RoutedEventArgs e)
        {
            if (((Control)sender).FindAncestorOfType<DrawingInputForm>()?.ImportSheet is { } import)
            {
                await import();
            }
        }

        internal void SelectStock(StockSheetInfo sheet)
        {
            HasSheetStock = true;
            SelectedStockSheetInfo = sheet;
        }

        internal bool TryImportDxf(string path)
        {
            List<CAMShapeTool> shapes;
            try
            {
                shapes = ImportDxfHelper.RetriveCamShapesFromFilePath(path, reportInvalidFormat: false);
            }
            catch (Exception error) when (error is IOException or UnauthorizedAccessException or InvalidDataException
                or FormatException or ArgumentException or OverflowException)
            {
                ExceptionHelper.LogError(error);
                return false;
            }
            if (shapes?.Count != 1 || shapes[0].CAMShapeParam.ClosedShapeOuterLayer == null)
            {
                return false;
            }

            CAMShapeTool cAMShapeTool = shapes[0];
            cAMShapeTool.CAMShapeParam.CommonCutObjects.Clear();
            cAMShapeTool.CAMShapeParam.MarkingShapes.Clear();
            cAMShapeTool.CAMShapeParam.OpenShapes.Clear();
            UnitPoint offSet = new(0.0 - cAMShapeTool.BoundingBox.X, 0.0 - cAMShapeTool.BoundingBox.Y);
            cAMShapeTool.Move(offSet);
            cAMShapeTool.UpdateMeasurementsAndLocation();
            RectangleF rectangleF = new(0.0, 0.0 - cAMShapeTool.BoundingBox.Height, cAMShapeTool.BoundingBox.Width, cAMShapeTool.BoundingBox.Height);
            RectangleTool rectangle = RectangleTool.GetRectangle(new RectangleParameter(new UnitPoint(0.0, 0.0), rectangleF.Width, rectangleF.Height));
            CloseShapeTool closeShapeTool = CloseShapeTool.CreateCloseShapeFromDrawObject(rectangle);
            if (closeShapeTool == null)
            {
                return false;
            }
            List<CloseShapeTool> usedOuterCloseShapes = ImportDxfHelper.GetUsedOuterCloseShapes(closeShapeTool, cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer);
            List<UsedPortionTool> list2 = new();
            for (int i = 0; i < usedOuterCloseShapes.Count; i++)
            {
                CloseShapeTool closeShapeTool_ = usedOuterCloseShapes[i];
                UsedPortionTool item = ImportDxfHelper.CreateUsedPortionTool(closeShapeTool_, bool_0: true);
                list2.Add(item);
            }
            for (int j = 0; j < cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects.Count; j++)
            {
                CloseShapeTool closeShapeTool_2 = cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects[j];
                UsedPortionTool item2 = ImportDxfHelper.CreateUsedPortionTool(closeShapeTool_2, bool_0: true);
                list2.Add(item2);
            }
            Geometry geometry = Display.CreateCamSheetGeometry(
                new Avalonia.Rect(rectangleF.X, rectangleF.Y, rectangleF.Width, rectangleF.Height), list2);
            StockUsedPortionInfo stockUsedPortionInfo = StockHelper.CreateUsedPortionInfo(list2);
            RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(stockUsedPortionInfo.UsedSheetDrawObjs.ToList());
            SelectedStockSheetInfo = new StockUsedSheetInfo
            {
                StockSheetInfoId = -1,
                MeasurementUnit = Configuration.GetConfiguration().MeasurementUnit,
                Height = geometry.Bounds.Height.Round(2),
                Width = geometry.Bounds.Width.Round(2),
                UsedPortionInfo = stockUsedPortionInfo,
                RemainingSheetWidth = Math.Round(boundingRectangle.Width, 2),
                RemainingSheetHeight = Math.Round(boundingRectangle.Height, 2)
            };
            IsDXFSheet = true;
            HasSheetStock = true;
            return true;
        }
    }
}
