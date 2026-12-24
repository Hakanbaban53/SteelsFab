using SteelsCAM.CadCam.Shared.Graphics.Geometry;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam.CAM.Sheets
{
    internal class SheetShapes
    {
        [field: CompilerGenerated]
        public int SheetID
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public List<RectangleF> Shapes
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public SheetShapes(int int1)
        {
            SheetID = int1;
            Shapes = [];
        }

        public SheetShapes(int int1, List<RectangleF> list1)
        {
            SheetID = int1;
            Shapes = list1;
        }

        public SheetShapes(int int1, RectangleF rectangleF0)
        {
            SheetID = int1;
            Shapes = [rectangleF0];
        }

        public void Add(RectangleF rectangleF0)
        {
            Shapes.Add(rectangleF0);
        }
    }
}
