namespace SteelsFab.Pipe.Geometry
{
    internal class DrawingObject(int shapeID, int ix)
    {
        public int shapeType = shapeID;

        public int indexNo = ix;
    }
}
