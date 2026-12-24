
using SteelsCAM.CadCam.Shared.Graphics.Geometry;

namespace SteelsCAM.CadCam.Shared.Core
{
    internal interface ISnapPoint
    {
        IDrawObject? Owner { get; }

        UnitPoint SnapPoint { get; }

        RectangleF BoundingRect { get; }

        string Text { get; set; }

        CommonEnums.SnapPointType Type { get; set; }

        bool IsAcquired { get; set; }

    }
}
