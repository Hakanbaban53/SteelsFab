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

        public SheetShapes(int sheetID, RectangleF shape)
        {
            SheetID = sheetID;
            Shapes = [shape];
        }

        public void Add(RectangleF shape)
        {
            Shapes.Add(shape);
        }
    }
}
