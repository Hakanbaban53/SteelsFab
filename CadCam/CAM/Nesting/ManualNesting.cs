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

        [CompilerGenerated]
        private static CAMShapeTool camshapeTool_0;

        [CompilerGenerated]
        private static CAMShapeTool camshapeTool_1;

        [CompilerGenerated]
        private static CloseShapeTool closeShapeTool_0;

        [CompilerGenerated]
        private static List<CAMShapeTool> list_0;

        [CompilerGenerated]
        private static string string_0;

        [CompilerGenerated]
        private static double double_0;

        public static CAMShapeTool CurrentShape
        {
            [CompilerGenerated]
            get
            {
                return camshapeTool_0;
            }
            [CompilerGenerated]
            set
            {
                camshapeTool_0 = value;
            }
        }

        public static CAMShapeTool CurrentShapeShadow
        {
            [CompilerGenerated]
            get
            {
                return camshapeTool_1;
            }
            [CompilerGenerated]
            set
            {
                camshapeTool_1 = value;
            }
        }

        public static CloseShapeTool CurrentShapeOffsetted
        {
            [CompilerGenerated]
            get
            {
                return closeShapeTool_0;
            }
            [CompilerGenerated]
            set
            {
                closeShapeTool_0 = value;
            }
        }

        public static List<CAMShapeTool> SheetShapes
        {
            [CompilerGenerated]
            get
            {
                return list_0;
            }
            [CompilerGenerated]
            set
            {
                list_0 = value;
            }
        }

        public static string PartFile
        {
            [CompilerGenerated]
            get
            {
                return string_0;
            }
            [CompilerGenerated]
            set
            {
                string_0 = value;
            }
        }

        public static UnitPoint ShapeLastPosition
        {
            get
            {
                return unitPoint_0;
            }
            set
            {
                unitPoint_0 = value;
            }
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

        public static double DistanceBetweenShapes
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
