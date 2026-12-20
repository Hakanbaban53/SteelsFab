using System.Collections.Generic;
using System.Runtime.CompilerServices;
using SteelsCAM.DrawingGeometry;

namespace SteelsCAM.CadCam
{
    public class SheetShapes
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

        public SheetShapes(int int_1)
        {
            SheetID = int_1;
            Shapes = [];
        }

        public SheetShapes(int int_1, List<RectangleF> list_1)
        {
            SheetID = int_1;
            Shapes = list_1;
        }

        public SheetShapes(int int_1, RectangleF rectangleF_0)
        {
            SheetID = int_1;
            Shapes = [rectangleF_0];
        }

        public void Add(RectangleF rectangleF_0)
        {
            Shapes.Add(rectangleF_0);
        }
    }
}
