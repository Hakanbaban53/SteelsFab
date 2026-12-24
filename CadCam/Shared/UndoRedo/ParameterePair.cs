using SteelsCAM.CadCam.Shared.Core;

namespace SteelsCAM.CadCam.Shared.UndoRedo
{
    internal class ParameterePair
    {
        public string? shapeId { get; set; }

        public required IShapeParameter OldShapeParam { get; set; }

        public required IShapeParameter NewShapeParam { get; set; }
    }
}
