using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Canvases;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using System;
using System.Collections.Generic;

namespace SteelsFab.CadCam.CAM.Nesting
{
    internal static class ManualNesting
    {
        private static UnitPoint unitPoint = UnitPoint.Empty;

        private static CommonCanvas? commonCanvas;

        private static RectangleLight? rectangleLight;

        public static CAMShapeTool? CurrentShape { get; set; }

        public static CAMShapeTool? CurrentShapeShadow { get; set; }

        public static CloseShapeTool? CurrentShapeOffsetted { get; set; }

        public static List<CAMShapeTool>? SheetShapes { get; set; }

        public static string PartFile { get; set; } = string.Empty;

        internal static CAMShapeTool RequireCurrentShape()
        {
            return CurrentShape ?? throw new InvalidOperationException("Manual nesting has no current shape.");
        }

        internal static CAMShapeTool RequireCurrentShapeShadow()
        {
            return CurrentShapeShadow ?? throw new InvalidOperationException("Manual nesting has no shadow shape.");
        }

        internal static CloseShapeTool RequireCurrentShapeOffsetted()
        {
            return CurrentShapeOffsetted ?? throw new InvalidOperationException("Manual nesting has no offset shape.");
        }

        public static UnitPoint ShapeLastPosition
        {
            get => unitPoint; set => unitPoint = value;
        }

        public static RectangleLight SheetRectangle
        {
            get
            {
                if (rectangleLight == null)
                {
                    SetSheetRectange(commonCanvas ?? throw new InvalidOperationException("Manual nesting has no canvas."));
                }
                return rectangleLight ?? throw new InvalidOperationException("Manual nesting could not create a sheet rectangle.");
            }
        }

        public static double DistanceBetweenShapes { get; set; }

        public static void SetCommand(CommonCanvas otherCommonCanvas)
        {
            ArgumentNullException.ThrowIfNull(otherCommonCanvas);
            if (otherCommonCanvas.CommandType != CommonEnums.ECommandType.ManualNesting)
            {
                otherCommonCanvas.SetCommand(CommonEnums.ECommandType.ManualNesting);
            }
            commonCanvas = otherCommonCanvas;
        }

        public static void SetSheetRectange(CommonCanvas commonCanvas)
        {
            ArgumentNullException.ThrowIfNull(commonCanvas);
            double num = commonCanvas.CanvasRect.X + commonCanvas.ConfigurationSettings.SheetLeftMargin;
            double top = commonCanvas.CanvasRect.Y + commonCanvas.ConfigurationSettings.SheetTopMargin;
            double usableWidth = commonCanvas.CanvasRect.Width - commonCanvas.ConfigurationSettings.SheetLeftMargin - commonCanvas.ConfigurationSettings.SheetRightMargin;
            double usableHeight = commonCanvas.CanvasRect.Height - commonCanvas.ConfigurationSettings.SheetBottomMargin - commonCanvas.ConfigurationSettings.SheetTopMargin;
            rectangleLight = RectangleLight.New(num, top, usableWidth, usableHeight);
        }

        public static void ClearAll()
        {
            unitPoint = UnitPoint.Empty;
            PartFile = string.Empty;
            CurrentShape = null;
            CurrentShapeShadow = null;
            CurrentShapeOffsetted = null;
            SheetShapes = null;
        }
    }
}
