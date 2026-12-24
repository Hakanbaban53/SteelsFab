using SteelsCAM.CadCam.CAM.Parts;
using SteelsCAM.CadCam.Shared.Canvases;
using SteelsCAM.CadCam.Shared.Core;
using SteelsCAM.CadCam.Shared.Graphics.Geometry;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam.CAM.Nesting
{
    internal static class ManualNesting
    {
        private static UnitPoint unitPoint_0 = UnitPoint.Empty;

        private static CommonCanvas? wpfcommonCanvas_0;

        private static RectangleLight? rectangleLight_0;

        [field: CompilerGenerated]
        public static CAMShapeTool? CurrentShape
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public static CAMShapeTool? CurrentShapeShadow
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public static CloseShapeTool? CurrentShapeOffsetted
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public static List<CAMShapeTool>? SheetShapes
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public static string PartFile
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        } = string.Empty;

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

        [field: CompilerGenerated]
        public static double DistanceBetweenShapes
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public static void SetCommand(CommonCanvas wpfcommonCanvas1)
        {
            ArgumentNullException.ThrowIfNull(wpfcommonCanvas1);
            if (wpfcommonCanvas1.CommandType != CommonEnums.eCommandType.ManualNesting)
            {
                wpfcommonCanvas1.SetCommand(CommonEnums.eCommandType.ManualNesting);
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
