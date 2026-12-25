using SteelsFab.CadCam.Shared.Core;

namespace SteelsFab.CadCam.Shared.UndoRedo
{
    internal class ParameterePair
    {
        public string? ShapeId { get; set; }

        public required IShapeParameter OldShapeParam { get; set; }

        public required IShapeParameter NewShapeParam { get; set; }
    }
}
