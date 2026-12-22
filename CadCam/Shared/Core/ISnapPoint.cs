using SteelsCAM.DrawingGeometry;

namespace SteelsCAM.CadCam
{
    public interface ISnapPoint
    {
        IDrawObject? Owner { get; }

        UnitPoint SnapPoint { get; }

        RectangleF BoundingRect { get; }

        string Text { get; set; }

        CommonEnums.SnapPointType Type { get; set; }

        bool IsAcquired { get; set; }

    }
}
