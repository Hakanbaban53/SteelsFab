using SteelsFab.CadCam.Shared.Graphics.Geometry;
using System.Collections.Generic;

namespace SteelsFab.CadCam.CAM.Sheets
{
    internal class SheetShapes
    {
        public int SheetID { get; set; }

        public List<RectangleF> Shapes { get; set; }

        public SheetShapes(int sheetID)
        {
            SheetID = sheetID;
            Shapes = [];
        }

        public SheetShapes(int sheetID, List<RectangleF> shapes)
        {
            SheetID = sheetID;
            Shapes = shapes;
        }

        public SheetShapes(int sheetID, RectangleF rectangleF0)
        {
            SheetID = sheetID;
            Shapes = [rectangleF0];
        }

        public void Add(RectangleF rectangleF0)
        {
            Shapes.Add(rectangleF0);
        }
    }
}
