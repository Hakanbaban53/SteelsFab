using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.DrawingDialogs;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using SteelsFab.CadCam.Shared.Rendering;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.VisualTree;
using Avalonia.Media;

namespace SteelsFab.CadCam.CAM.Sheets
{
    internal class NewSheetInputParam
    {
        [field: CompilerGenerated]
        [LocalizedDisplayName("Length")]
        [MaxDoubleValueLength(7)]
        [LocCategory("")]
        [GreaterThanZeroValue]
        [LocalizedDescription("ENTER_SHEET_SIZE")]
        public double Width
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        [GreaterThanZeroValue]
        [LocalizedDescription("ENTER_SHEET_SIZE")]
        [MaxDoubleValueLength(7)]
        [LocalizedDisplayName("Width")]
        [LocCategory("")]
        public double Height
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public StockSheetInfo? SelectedStockSheetInfo
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public bool HasSheetStock
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public bool IsDXFSheet
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [LocalizedDisplayName("STOCK_MANAGEMENT")]
        [LocCategory("STOCK_MANAGEMENT")]
        private async void SelectStockSheet(object sender, RoutedEventArgs e)
        {
            if (((Control)sender).FindAncestorOfType<DrawingInputForm>()?.SelectStock is { } select)
            {
                await select().ConfigureAwait(true);
            }
        }

        [LocalizedDisplayName("ImportDxf")]
        [LocCategory("ImportDxf")]
        private async void ImportSheetDxf(object sender, RoutedEventArgs e)
        {
            if (((Control)sender).FindAncestorOfType<DrawingInputForm>()?.ImportSheet is { } import)
            {
                await import().ConfigureAwait(true);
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
            IReadOnlyList<CloseShapeTool> usedOuterCloseShapes = ImportDxfHelper.GetUsedOuterCloseShapes(closeShapeTool, cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer());
            List<UsedPortionTool> list2 = [];
            for (int i = 0; i < usedOuterCloseShapes.Count; i++)
            {
                CloseShapeTool closeShapeTool_ = usedOuterCloseShapes[i];
                UsedPortionTool item = ImportDxfHelper.CreateUsedPortionTool(closeShapeTool_, bool0: true);
                list2.Add(item);
            }
            for (int j = 0; j < cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects.Count; j++)
            {
                CloseShapeTool closeShapeTool_2 = cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects[j];
                UsedPortionTool item2 = ImportDxfHelper.CreateUsedPortionTool(closeShapeTool_2, bool0: true);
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
