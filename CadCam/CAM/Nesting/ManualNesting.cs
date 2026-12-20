using System.Collections.Generic;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.Canvases;
using SteelsCAM.DrawingGeometry;

namespace SteelsCAM.CadCam
{
    public class ManualNesting
    {
        private static UnitPoint unitPoint_0;

        private static CommonCanvas wpfcommonCanvas_0;

        private static RectangleLight rectangleLight_0;

        [field: CompilerGenerated]
        public static CAMShapeTool CurrentShape
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public static CAMShapeTool CurrentShapeShadow
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public static CloseShapeTool CurrentShapeOffsetted
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public static List<CAMShapeTool> SheetShapes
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
                    SetSheetRectange(wpfcommonCanvas_0);
                }
                return rectangleLight_0;
            }
        }

        [field: CompilerGenerated]
        public static double DistanceBetweenShapes
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public static void SetCommand(CommonCanvas wpfcommonCanvas_1)
        {
            if (wpfcommonCanvas_1.CommandType != CommonEnums.eCommandType.ManualNesting)
            {
                wpfcommonCanvas_1.SetCommand(CommonEnums.eCommandType.ManualNesting);
            }
            wpfcommonCanvas_0 = wpfcommonCanvas_1;
        }

        public static void SetSheetRectange(CommonCanvas wpfcommonCanvas_1)
        {
            double num = wpfcommonCanvas_1.CanvasRect.X + wpfcommonCanvas_1.ConfigurationSettings.SheetLeftMargin;
            double double_ = wpfcommonCanvas_1.CanvasRect.Y + wpfcommonCanvas_1.ConfigurationSettings.SheetTopMargin;
            double double_2 = wpfcommonCanvas_1.CanvasRect.Width - wpfcommonCanvas_1.ConfigurationSettings.SheetLeftMargin - wpfcommonCanvas_1.ConfigurationSettings.SheetRightMargin;
            double double_3 = wpfcommonCanvas_1.CanvasRect.Height - wpfcommonCanvas_1.ConfigurationSettings.SheetBottomMargin - wpfcommonCanvas_1.ConfigurationSettings.SheetTopMargin;
            rectangleLight_0 = RectangleLight.New(num, double_, double_2, double_3);
        }

        static ManualNesting()
        {
            unitPoint_0 = UnitPoint.Empty;
            rectangleLight_0 = null;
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
