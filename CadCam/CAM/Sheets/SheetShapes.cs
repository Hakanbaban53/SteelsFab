using System.Collections.Generic;
using System.Runtime.CompilerServices;
using SteelsCAM.DrawingGeometry;

namespace SteelsCAM.CadCam
{
    public class SheetShapes
    {
        [CompilerGenerated]
        private int int_0;

        [CompilerGenerated]
        private List<RectangleF> list_0;

        public int SheetID
        {
            [CompilerGenerated]
            get
            {
                return int_0;
            }
            [CompilerGenerated]
            set
            {
                int_0 = value;
            }
        }

        public List<RectangleF> Shapes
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

        public SheetShapes(int int_1)
        {
            SheetID = int_1;
            Shapes = new List<RectangleF>();
        }

        public SheetShapes(int int_1, List<RectangleF> list_1)
        {
            SheetID = int_1;
            Shapes = list_1;
        }

        public SheetShapes(int int_1, RectangleF rectangleF_0)
        {
            SheetID = int_1;
            Shapes = new List<RectangleF>();
            Shapes.Add(rectangleF_0);
        }

        public void Add(RectangleF rectangleF_0)
        {
            Shapes.Add(rectangleF_0);
        }
    }
}
