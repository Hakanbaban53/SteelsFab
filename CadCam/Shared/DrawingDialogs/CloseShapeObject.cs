using SteelsFab.CadCam.Shared.Core;

namespace SteelsFab.CadCam.Shared.DrawingDialogs
{
    internal class CloseShapeObject
    {
        public string? Id { get; set; }

        public required IDrawObject OuterObject { get; set; }

        public required IDrawObject SheetObject { get; set; }

        public bool ConnectedAtSp { get; set; }
    }
}
