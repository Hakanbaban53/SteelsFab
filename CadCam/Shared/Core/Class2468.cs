using System.Collections.Generic;
using SteelsCAM.CadCam;

internal class Class2468 : IEqualityComparer<QuadrantDrawingObject>
{
    public bool Equals(QuadrantDrawingObject x, QuadrantDrawingObject y)
    {
        return x.DrawingObject.Id == y.DrawingObject.Id;
    }

    public int GetHashCode(QuadrantDrawingObject obj)
    {
        return obj.DrawingObject.Id.GetHashCode();
    }
}
