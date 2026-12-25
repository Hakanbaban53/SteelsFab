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
        private static UnitPoint unitPoint_0 = UnitPoint.Empty;

        private static CommonCanvas? wpfcommonCanvas_0;

        private static RectangleLight? rectangleLight_0;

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
            get => unitPoint_0; set => unitPoint_0 = value;
        }

        public static RectangleLight SheetRectangle
        {
            get
            {
                if (rectangleLight_0 == null)
                {
                    SetSheetRectange(wpfcommonCanvas_0 ?? throw new InvalidOperationException("Manual nesting has no canvas."));
                }
                return rectangleLight_0 ?? throw new InvalidOperationException("Manual nesting could not create a sheet rectangle.");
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
            wpfcommonCanvas_0 = wpfcommonCanvas1;
        }

        public static void SetSheetRectange(CommonCanvas wpfcommonCanvas1)
        {
            ArgumentNullException.ThrowIfNull(wpfcommonCanvas1);
            double num = wpfcommonCanvas1.CanvasRect.X + wpfcommonCanvas1.ConfigurationSettings.SheetLeftMargin;
            double double_ = wpfcommonCanvas1.CanvasRect.Y + wpfcommonCanvas1.ConfigurationSettings.SheetTopMargin;
            double double_2 = wpfcommonCanvas1.CanvasRect.Width - wpfcommonCanvas1.ConfigurationSettings.SheetLeftMargin - wpfcommonCanvas1.ConfigurationSettings.SheetRightMargin;
            double double_3 = wpfcommonCanvas1.CanvasRect.Height - wpfcommonCanvas1.ConfigurationSettings.SheetBottomMargin - wpfcommonCanvas1.ConfigurationSettings.SheetTopMargin;
            rectangleLight_0 = RectangleLight.New(num, double_, double_2, double_3);
        }

        public static void ClearAll()
        {
            unitPoint_0 = UnitPoint.Empty;
            PartFile = string.Empty;
            CurrentShape = null;
            CurrentShapeShadow = null;
            CurrentShapeOffsetted = null;
            SheetShapes = null;
        }
    }
}
