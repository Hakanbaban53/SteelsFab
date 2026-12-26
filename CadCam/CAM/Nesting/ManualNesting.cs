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

        public static void SetCommand(CommonCanvas wpfcommonCanvas1)
        {
            ArgumentNullException.ThrowIfNull(wpfcommonCanvas1);
            if (wpfcommonCanvas1.CommandType != CommonEnums.ECommandType.ManualNesting)
            {
                wpfcommonCanvas1.SetCommand(CommonEnums.ECommandType.ManualNesting);
            }
            commonCanvas = wpfcommonCanvas1;
        }

        public static void SetSheetRectange(CommonCanvas wpfcommonCanvas1)
        {
            ArgumentNullException.ThrowIfNull(wpfcommonCanvas1);
            double num = wpfcommonCanvas1.CanvasRect.X + wpfcommonCanvas1.ConfigurationSettings.SheetLeftMargin;
            double top = wpfcommonCanvas1.CanvasRect.Y + wpfcommonCanvas1.ConfigurationSettings.SheetTopMargin;
            double usableWidth = wpfcommonCanvas1.CanvasRect.Width - wpfcommonCanvas1.ConfigurationSettings.SheetLeftMargin - wpfcommonCanvas1.ConfigurationSettings.SheetRightMargin;
            double usableHeight = wpfcommonCanvas1.CanvasRect.Height - wpfcommonCanvas1.ConfigurationSettings.SheetBottomMargin - wpfcommonCanvas1.ConfigurationSettings.SheetTopMargin;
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
